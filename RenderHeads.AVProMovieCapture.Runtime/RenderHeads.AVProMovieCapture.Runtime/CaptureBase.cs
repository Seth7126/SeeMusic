using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000039 RID: 57
	public class CaptureBase : MonoBehaviour
	{
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00014208 File Offset: 0x00012408
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x00014258 File Offset: 0x00012458
		public unsafe OutputTarget OutputTarget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_OutputTarget_Public_get_OutputTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_OutputTarget_Public_set_Void_OutputTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x000142AC File Offset: 0x000124AC
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x000142FC File Offset: 0x000124FC
		public unsafe CaptureBase.OutputPath OutputFolder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_OutputFolder_Public_get_OutputPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_OutputFolder_Public_set_Void_OutputPath_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x00014350 File Offset: 0x00012550
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x0001439C File Offset: 0x0001259C
		public unsafe string OutputFolderPath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_OutputFolderPath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_OutputFolderPath_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x000143F8 File Offset: 0x000125F8
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00014444 File Offset: 0x00012644
		public unsafe string FilenamePrefix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_FilenamePrefix_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_FilenamePrefix_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x000144A0 File Offset: 0x000126A0
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x000144F0 File Offset: 0x000126F0
		public unsafe bool AppendFilenameTimestamp
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_AppendFilenameTimestamp_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_AppendFilenameTimestamp_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00014544 File Offset: 0x00012744
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00014594 File Offset: 0x00012794
		public unsafe bool AllowManualFileExtension
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_AllowManualFileExtension_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_AllowManualFileExtension_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x000145E8 File Offset: 0x000127E8
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x00014634 File Offset: 0x00012834
		public unsafe string FilenameExtension
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_FilenameExtension_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_FilenameExtension_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00014690 File Offset: 0x00012890
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x000146DC File Offset: 0x000128DC
		public unsafe string NamedPipePath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_NamedPipePath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_NamedPipePath_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00014738 File Offset: 0x00012938
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00014788 File Offset: 0x00012988
		public unsafe bool WriteOrientationMetadata
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_WriteOrientationMetadata_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_WriteOrientationMetadata_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x000147DC File Offset: 0x000129DC
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x0001482C File Offset: 0x00012A2C
		public unsafe int ImageSequenceStartFrame
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_ImageSequenceStartFrame_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_ImageSequenceStartFrame_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00014880 File Offset: 0x00012A80
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x000148D0 File Offset: 0x00012AD0
		public unsafe int ImageSequenceZeroDigits
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_ImageSequenceZeroDigits_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_ImageSequenceZeroDigits_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x00014924 File Offset: 0x00012B24
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00014974 File Offset: 0x00012B74
		public unsafe bool UseMotionBlur
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_UseMotionBlur_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_UseMotionBlur_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x000149C8 File Offset: 0x00012BC8
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00014A18 File Offset: 0x00012C18
		public unsafe int MotionBlurSamples
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_MotionBlurSamples_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_MotionBlurSamples_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00014A6C File Offset: 0x00012C6C
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00014AC4 File Offset: 0x00012CC4
		public unsafe Il2CppReferenceArray<Camera> MotionBlurCameras
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_MotionBlurCameras_Public_get_Il2CppReferenceArray_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Camera>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052146, XrefRangeEnd = 1052147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_MotionBlurCameras_Public_set_Void_Il2CppReferenceArray_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00014B20 File Offset: 0x00012D20
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x00014B78 File Offset: 0x00012D78
		public unsafe MotionBlur MotionBlur
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_MotionBlur_Public_get_MotionBlur_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MotionBlur>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_MotionBlur_Public_set_Void_MotionBlur_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00014BD4 File Offset: 0x00012DD4
		public unsafe Transparency Transparency
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_Transparency_Public_get_Transparency_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00014C24 File Offset: 0x00012E24
		public unsafe static HashSet<string> ActiveFilePaths
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052147, XrefRangeEnd = 1052151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_ActiveFilePaths_Public_Static_get_HashSet_1_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr3) : null;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00014C6C File Offset: 0x00012E6C
		public unsafe string LastFilePath
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_LastFilePath_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00014CB8 File Offset: 0x00012EB8
		public unsafe UnityEvent OnCaptureStart
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_OnCaptureStart_Public_get_UnityEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr3) : null;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00014D10 File Offset: 0x00012F10
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x00014D68 File Offset: 0x00012F68
		public unsafe Action<FileWritingHandler> BeginFinalFileWritingAction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_BeginFinalFileWritingAction_Public_get_Action_1_FileWritingHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<FileWritingHandler>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_BeginFinalFileWritingAction_Public_set_Void_Action_1_FileWritingHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x00014DC4 File Offset: 0x00012FC4
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x00014E1C File Offset: 0x0001301C
		public unsafe Action<FileWritingHandler> CompletedFileWritingAction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_CompletedFileWritingAction_Public_get_Action_1_FileWritingHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<FileWritingHandler>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052151, XrefRangeEnd = 1052152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_CompletedFileWritingAction_Public_set_Void_Action_1_FileWritingHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00014E78 File Offset: 0x00013078
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x00014EC8 File Offset: 0x000130C8
		public unsafe CaptureBase.Resolution CameraRenderResolution
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_CameraRenderResolution_Public_get_Resolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_CameraRenderResolution_Public_set_Void_Resolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00014F1C File Offset: 0x0001311C
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00014F6C File Offset: 0x0001316C
		public unsafe Vector2 CameraRenderCustomResolution
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_CameraRenderCustomResolution_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_CameraRenderCustomResolution_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00014FC0 File Offset: 0x000131C0
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x00015010 File Offset: 0x00013210
		public unsafe int CameraRenderAntiAliasing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_CameraRenderAntiAliasing_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_CameraRenderAntiAliasing_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00015064 File Offset: 0x00013264
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x000150B4 File Offset: 0x000132B4
		public unsafe bool IsRealTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_IsRealTime_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_IsRealTime_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00015108 File Offset: 0x00013308
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00015158 File Offset: 0x00013358
		public unsafe bool PersistAcrossSceneLoads
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_PersistAcrossSceneLoads_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_PersistAcrossSceneLoads_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x000151AC File Offset: 0x000133AC
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x000151FC File Offset: 0x000133FC
		public unsafe AudioCaptureSource AudioCaptureSource
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_AudioCaptureSource_Public_get_AudioCaptureSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_AudioCaptureSource_Public_set_Void_AudioCaptureSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00015250 File Offset: 0x00013450
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x000152A0 File Offset: 0x000134A0
		public unsafe int ManualAudioSampleRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_ManualAudioSampleRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_ManualAudioSampleRate_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x000152F4 File Offset: 0x000134F4
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x00015344 File Offset: 0x00013544
		public unsafe int ManualAudioChannelCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_ManualAudioChannelCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_ManualAudioChannelCount_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00015398 File Offset: 0x00013598
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x000153F0 File Offset: 0x000135F0
		public unsafe UnityAudioCapture UnityAudioCapture
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 127531, RefRangeEnd = 127532, XrefRangeStart = 127531, XrefRangeEnd = 127532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_UnityAudioCapture_Public_get_UnityAudioCapture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityAudioCapture>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_UnityAudioCapture_Public_set_Void_UnityAudioCapture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x0001544C File Offset: 0x0001364C
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x0001549C File Offset: 0x0001369C
		public unsafe int ForceAudioInputDeviceIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_ForceAudioInputDeviceIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1052153, RefRangeEnd = 1052157, XrefRangeStart = 1052152, XrefRangeEnd = 1052153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_ForceAudioInputDeviceIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x000154F0 File Offset: 0x000136F0
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00015540 File Offset: 0x00013740
		public unsafe float FrameRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_FrameRate_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1052157, RefRangeEnd = 1052159, XrefRangeStart = 1052157, XrefRangeEnd = 1052157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_FrameRate_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00015594 File Offset: 0x00013794
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x000155E4 File Offset: 0x000137E4
		public unsafe StartTriggerMode StartTrigger
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_StartTrigger_Public_get_StartTriggerMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_StartTrigger_Public_set_Void_StartTriggerMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00015638 File Offset: 0x00013838
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00015688 File Offset: 0x00013888
		public unsafe StartDelayMode StartDelay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_StartDelay_Public_get_StartDelayMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_StartDelay_Public_set_Void_StartDelayMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x000156DC File Offset: 0x000138DC
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0001572C File Offset: 0x0001392C
		public unsafe float StartDelaySeconds
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_StartDelaySeconds_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_StartDelaySeconds_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00015780 File Offset: 0x00013980
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x000157D0 File Offset: 0x000139D0
		public unsafe StopMode StopMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_StopMode_Public_get_StopMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_StopMode_Public_set_Void_StopMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00015824 File Offset: 0x00013A24
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x00015874 File Offset: 0x00013A74
		public unsafe int StopAfterFramesElapsed
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_StopAfterFramesElapsed_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_StopAfterFramesElapsed_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x000158C8 File Offset: 0x00013AC8
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x00015918 File Offset: 0x00013B18
		public unsafe float StopAfterSecondsElapsed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_StopAfterSecondsElapsed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_StopAfterSecondsElapsed_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0001596C File Offset: 0x00013B6C
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x000159BC File Offset: 0x00013BBC
		public unsafe bool PauseCaptureOnAppPause
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_PauseCaptureOnAppPause_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_PauseCaptureOnAppPause_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00015A10 File Offset: 0x00013C10
		public unsafe CaptureStats CaptureStats
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_CaptureStats_Public_get_CaptureStats_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CaptureStats>(intPtr3) : null;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00015A68 File Offset: 0x00013C68
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x00015AC0 File Offset: 0x00013CC0
		public unsafe Il2CppStringArray VideoCodecPriorityWindows
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_VideoCodecPriorityWindows_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052159, XrefRangeEnd = 1052161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_VideoCodecPriorityWindows_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00015B1C File Offset: 0x00013D1C
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00015B74 File Offset: 0x00013D74
		public unsafe Il2CppStringArray VideoCodecPriorityMacOS
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_VideoCodecPriorityMacOS_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052161, XrefRangeEnd = 1052163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_VideoCodecPriorityMacOS_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00015BD0 File Offset: 0x00013DD0
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00015C28 File Offset: 0x00013E28
		public unsafe Il2CppStringArray AudioCodecPriorityWindows
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_AudioCodecPriorityWindows_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052163, XrefRangeEnd = 1052165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_AudioCodecPriorityWindows_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00015C84 File Offset: 0x00013E84
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00015CDC File Offset: 0x00013EDC
		public unsafe Il2CppStringArray AudioCodecPriorityMacOS
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_AudioCodecPriorityMacOS_Public_get_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052165, XrefRangeEnd = 1052167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_AudioCodecPriorityMacOS_Public_set_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00015D38 File Offset: 0x00013F38
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x00015D88 File Offset: 0x00013F88
		public unsafe int TimelapseScale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_TimelapseScale_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_TimelapseScale_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00015DDC File Offset: 0x00013FDC
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00015E2C File Offset: 0x0001402C
		public unsafe CaptureBase.FrameUpdateMode FrameUpdate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_FrameUpdate_Public_get_FrameUpdateMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_FrameUpdate_Public_set_Void_FrameUpdateMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00015E80 File Offset: 0x00014080
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00015ED0 File Offset: 0x000140D0
		public unsafe CaptureBase.DownScale ResolutionDownScale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_ResolutionDownScale_Public_get_DownScale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_ResolutionDownScale_Public_set_Void_DownScale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00015F24 File Offset: 0x00014124
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00015F74 File Offset: 0x00014174
		public unsafe Vector2 ResolutionDownscaleCustom
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_ResolutionDownscaleCustom_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_ResolutionDownscaleCustom_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x00015FC8 File Offset: 0x000141C8
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x00016018 File Offset: 0x00014218
		public unsafe bool FlipVertically
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_FlipVertically_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_FlipVertically_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0001606C File Offset: 0x0001426C
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x000160BC File Offset: 0x000142BC
		public unsafe bool UseWaitForEndOfFrame
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_UseWaitForEndOfFrame_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_UseWaitForEndOfFrame_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x00016110 File Offset: 0x00014310
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x00016160 File Offset: 0x00014360
		public unsafe bool LogCaptureStartStop
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_LogCaptureStartStop_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_LogCaptureStartStop_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x000161B4 File Offset: 0x000143B4
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x00016204 File Offset: 0x00014404
		public unsafe bool AllowOfflineVSyncDisable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_AllowOfflineVSyncDisable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_AllowOfflineVSyncDisable_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x00016258 File Offset: 0x00014458
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x000162A8 File Offset: 0x000144A8
		public unsafe bool SupportTextureRecreate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_SupportTextureRecreate_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_SupportTextureRecreate_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x000162FC File Offset: 0x000144FC
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x00016354 File Offset: 0x00014554
		public unsafe TimelineController TimelineController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_TimelineController_Public_get_TimelineController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimelineController>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052167, XrefRangeEnd = 1052168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_TimelineController_Public_set_Void_TimelineController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x000163B0 File Offset: 0x000145B0
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x00016408 File Offset: 0x00014608
		public unsafe VideoPlayerController VideoPlayerController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_VideoPlayerController_Public_get_VideoPlayerController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VideoPlayerController>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_VideoPlayerController_Public_set_Void_VideoPlayerController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00016464 File Offset: 0x00014664
		public unsafe Codec SelectedVideoCodec
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_SelectedVideoCodec_Public_get_Codec_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Codec>(intPtr3) : null;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x000164BC File Offset: 0x000146BC
		public unsafe Codec SelectedAudioCodec
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_SelectedAudioCodec_Public_get_Codec_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Codec>(intPtr3) : null;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00016514 File Offset: 0x00014714
		public unsafe Device SelectedAudioInputDevice
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_SelectedAudioInputDevice_Public_get_Device_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Device>(intPtr3) : null;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0001656C File Offset: 0x0001476C
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x000165BC File Offset: 0x000147BC
		public unsafe int NativeForceVideoCodecIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_NativeForceVideoCodecIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_NativeForceVideoCodecIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00016610 File Offset: 0x00014810
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x00016660 File Offset: 0x00014860
		public unsafe int NativeForceAudioCodecIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_NativeForceAudioCodecIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_NativeForceAudioCodecIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x000166B4 File Offset: 0x000148B4
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x00016704 File Offset: 0x00014904
		public unsafe ImageSequenceFormat NativeImageSequenceFormat
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_NativeImageSequenceFormat_Public_get_ImageSequenceFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 843493, RefRangeEnd = 843498, XrefRangeStart = 843493, XrefRangeEnd = 843498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_NativeImageSequenceFormat_Public_set_Void_ImageSequenceFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00016758 File Offset: 0x00014958
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NativePlugin.Platform GetCurrentPlatform()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetCurrentPlatform_Protected_Static_Platform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0001679C File Offset: 0x0001499C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1052171, RefRangeEnd = 1052173, XrefRangeStart = 1052168, XrefRangeEnd = 1052171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EncoderHints GetEncoderHints(NativePlugin.Platform platform = NativePlugin.Platform.Current)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref platform;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetEncoderHints_Public_EncoderHints_Platform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EncoderHints>(intPtr3) : null;
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00016804 File Offset: 0x00014A04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052173, XrefRangeEnd = 1052177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEncoderHints(EncoderHints hints, NativePlugin.Platform platform = NativePlugin.Platform.Current)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hints);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref platform;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_SetEncoderHints_Public_Void_EncoderHints_Platform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00016870 File Offset: 0x00014A70
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateMediaGallery(string videoFilePath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(videoFilePath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_UpdateMediaGallery_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x000168BC File Offset: 0x00014ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052177, XrefRangeEnd = 1052284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001690C File Offset: 0x00014B0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1052294, RefRangeEnd = 1052296, XrefRangeStart = 1052284, XrefRangeEnd = 1052294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0001695C File Offset: 0x00014B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052296, XrefRangeEnd = 1052310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SelectCodec(ref Codec codec, CodecList codecList, int forceCodecIndex, Il2CppStringArray codecPriorityList, MediaApi matchMediaApi, bool allowFallbackToFirstCodec, bool logFallbackWarning)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(codec);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(codecList);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceCodecIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(codecPriorityList);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matchMediaApi;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowFallbackToFirstCodec;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref logFallbackWarning;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_SelectCodec_Private_Static_Boolean_byref_Codec_CodecList_Int32_Il2CppStringArray_MediaApi_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			codec = ((intPtr4 == 0) ? null : new Codec(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00016A50 File Offset: 0x00014C50
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1052344, RefRangeEnd = 1052353, XrefRangeStart = 1052310, XrefRangeEnd = 1052344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Codec SelectVideoCodec(bool isStartingCapture = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isStartingCapture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_SelectVideoCodec_Public_Codec_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Codec>(intPtr3) : null;
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00016AB8 File Offset: 0x00014CB8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1052375, RefRangeEnd = 1052385, XrefRangeStart = 1052353, XrefRangeEnd = 1052375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Codec SelectAudioCodec()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_SelectAudioCodec_Public_Codec_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Codec>(intPtr3) : null;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00016B10 File Offset: 0x00014D10
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1052403, RefRangeEnd = 1052409, XrefRangeStart = 1052385, XrefRangeEnd = 1052403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Device SelectAudioInputDevice()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_SelectAudioInputDevice_Public_Device_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Device>(intPtr3) : null;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00016B68 File Offset: 0x00014D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052409, XrefRangeEnd = 1052415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetRecordingResolution(int width, int height, CaptureBase.DownScale downscale, Vector2 maxVideoSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref downscale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxVideoSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetRecordingResolution_Public_Static_Vector2_Int32_Int32_DownScale_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00016BF4 File Offset: 0x00014DF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052415, XrefRangeEnd = 1052421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectRecordingResolution(int width, int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_SelectRecordingResolution_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00016C5C File Offset: 0x00014E5C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1052454, RefRangeEnd = 1052457, XrefRangeStart = 1052421, XrefRangeEnd = 1052454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_OnDestroy_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00016CAC File Offset: 0x00014EAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052457, XrefRangeEnd = 1052464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00016CF0 File Offset: 0x00014EF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1052481, RefRangeEnd = 1052482, XrefRangeStart = 1052464, XrefRangeEnd = 1052481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreePendingFileWrites()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_FreePendingFileWrites_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00016D34 File Offset: 0x00014F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052482, XrefRangeEnd = 1052486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationQuit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00016D78 File Offset: 0x00014F78
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationFocus(bool focusStatus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref focusStatus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00016DCC File Offset: 0x00014FCC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnApplicationPause(bool pauseStatus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pauseStatus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00016E20 File Offset: 0x00015020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052486, XrefRangeEnd = 1052491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EncodeTexture(Texture2D texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_EncodeTexture_Protected_Void_Texture2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00016E7C File Offset: 0x0001507C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1052495, RefRangeEnd = 1052502, XrefRangeStart = 1052491, XrefRangeEnd = 1052495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsUsingUnityAudioComponent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_IsUsingUnityAudioComponent_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00016ECC File Offset: 0x000150CC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1052506, RefRangeEnd = 1052519, XrefRangeStart = 1052502, XrefRangeEnd = 1052506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsUsingMotionBlur()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_IsUsingMotionBlur_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00016F1C File Offset: 0x0001511C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052519, XrefRangeEnd = 1052524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void EncodePointer(IntPtr ptr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_EncodePointer_Public_Virtual_New_Void_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00016F7C File Offset: 0x0001517C
		[CallerCount(0)]
		public unsafe bool IsPrepared()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_IsPrepared_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00016FCC File Offset: 0x000151CC
		[CallerCount(0)]
		public unsafe bool IsCapturing()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_IsCapturing_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001701C File Offset: 0x0001521C
		[CallerCount(0)]
		public unsafe bool IsPaused()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_IsPaused_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0001706C File Offset: 0x0001526C
		[CallerCount(0)]
		public unsafe int GetRecordingWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetRecordingWidth_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000170BC File Offset: 0x000152BC
		[CallerCount(0)]
		public unsafe int GetRecordingHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetRecordingHeight_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001710C File Offset: 0x0001530C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052524, XrefRangeEnd = 1052584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GenerateTimestampedFilename(string filenamePrefix, string filenameExtension)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filenamePrefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filenameExtension);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_GenerateTimestampedFilename_Protected_Virtual_New_String_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00017194 File Offset: 0x00015394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052584, XrefRangeEnd = 1052612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFolder(CaptureBase.OutputPath outputPathType, string path)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref outputPathType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetFolder_Private_Static_String_OutputPath_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000171FC File Offset: 0x000153FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1052647, RefRangeEnd = 1052648, XrefRangeStart = 1052612, XrefRangeEnd = 1052647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GenerateFilePath(CaptureBase.OutputPath outputPathType, string path, string filename)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref outputPathType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GenerateFilePath_Private_Static_String_OutputPath_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001727C File Offset: 0x0001547C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052648, XrefRangeEnd = 1052651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasExtension(string path, string extension)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(extension);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_HasExtension_Protected_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000172EC File Offset: 0x000154EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1052769, RefRangeEnd = 1052770, XrefRangeStart = 1052651, XrefRangeEnd = 1052769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateFilename()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GenerateFilename_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00017330 File Offset: 0x00015530
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052770, XrefRangeEnd = 1052806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityAudioCapture FindOrCreateUnityAudioCapture(bool logWarnings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref logWarnings;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_FindOrCreateUnityAudioCapture_Public_UnityAudioCapture_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityAudioCapture>(intPtr3) : null;
			}
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00017398 File Offset: 0x00015598
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1052903, RefRangeEnd = 1052904, XrefRangeStart = 1052806, XrefRangeEnd = 1052903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateEditionFeatures()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_ValidateEditionFeatures_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000173E8 File Offset: 0x000155E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052904, XrefRangeEnd = 1052978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool PrepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00017444 File Offset: 0x00015644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052978, XrefRangeEnd = 1052984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QueueStartCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_QueueStartCapture_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00017488 File Offset: 0x00015688
		[CallerCount(0)]
		public unsafe bool IsStartCaptureQueued()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_IsStartCaptureQueued_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000174D8 File Offset: 0x000156D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052984, XrefRangeEnd = 1052987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateInjectionOptions(StereoPacking stereoPacking, SphericalVideoLayout sphericalVideoLayout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stereoPacking;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sphericalVideoLayout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_UpdateInjectionOptions_Protected_Void_StereoPacking_SphericalVideoLayout_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00017540 File Offset: 0x00015740
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1053021, RefRangeEnd = 1053028, XrefRangeStart = 1052987, XrefRangeEnd = 1053021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_StartCapture_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00017590 File Offset: 0x00015790
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1053035, RefRangeEnd = 1053037, XrefRangeStart = 1053028, XrefRangeEnd = 1053035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PauseCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_PauseCapture_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x000175D4 File Offset: 0x000157D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1053044, RefRangeEnd = 1053046, XrefRangeStart = 1053037, XrefRangeEnd = 1053044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResumeCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_ResumeCapture_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00017618 File Offset: 0x00015818
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1053046, RefRangeEnd = 1053049, XrefRangeStart = 1053046, XrefRangeEnd = 1053046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancelCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_CancelCapture_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001765C File Offset: 0x0001585C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1053064, RefRangeEnd = 1053065, XrefRangeStart = 1053049, XrefRangeEnd = 1053064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DeleteCapture(OutputTarget outputTarget, string path)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref outputTarget;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_DeleteCapture_Public_Static_Void_OutputTarget_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x000176BC File Offset: 0x000158BC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnprepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0001770C File Offset: 0x0001590C
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x00017748 File Offset: 0x00015948
		public unsafe static string LastFileSaved
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1053070, RefRangeEnd = 1053074, XrefRangeStart = 1053065, XrefRangeEnd = 1053070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_get_LastFileSaved_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1053077, RefRangeEnd = 1053078, XrefRangeStart = 1053074, XrefRangeEnd = 1053077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_set_LastFileSaved_Public_Static_set_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00017794 File Offset: 0x00015994
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1053082, RefRangeEnd = 1053087, XrefRangeStart = 1053078, XrefRangeEnd = 1053082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderThreadEvent(NativePlugin.PluginEvent renderEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderEvent;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_RenderThreadEvent_Protected_Void_PluginEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x000177E8 File Offset: 0x000159E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053087, XrefRangeEnd = 1053187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void StopCapture(bool skipPendingFrames = false, bool ignorePendingFileWrites = false, bool deleteCapture = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skipPendingFrames;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignorePendingFileWrites;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deleteCapture;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_StopCapture_Public_Virtual_New_Void_Boolean_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00017870 File Offset: 0x00015A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053187, XrefRangeEnd = 1053189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MP4FileProcessing.Options CreatePostOperationsOptions(VideoEncoderHints hints, string finalFilePath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hints);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(finalFilePath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_CreatePostOperationsOptions_Private_Static_Options_VideoEncoderHints_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new MP4FileProcessing.Options(intPtr);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000178DC File Offset: 0x00015ADC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1053207, RefRangeEnd = 1053209, XrefRangeStart = 1053189, XrefRangeEnd = 1053207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanApplyPostOperations(string filePath, VideoEncoderHints hints, string finalFilePath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hints);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(finalFilePath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_CanApplyPostOperations_Private_Static_Boolean_String_VideoEncoderHints_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00017964 File Offset: 0x00015B64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1053232, RefRangeEnd = 1053233, XrefRangeStart = 1053209, XrefRangeEnd = 1053232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPostOperations(string filePath, VideoEncoderHints hints, string finalFilePath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hints);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(finalFilePath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_ApplyPostOperations_Protected_Void_String_VideoEncoderHints_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x000179F0 File Offset: 0x00015BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053233, XrefRangeEnd = 1053234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToggleCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_ToggleCapture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00017A34 File Offset: 0x00015C34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1053242, RefRangeEnd = 1053245, XrefRangeStart = 1053234, XrefRangeEnd = 1053242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEnoughDiskSpace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_IsEnoughDiskSpace_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00017A84 File Offset: 0x00015C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053245, XrefRangeEnd = 1053250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanContinue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_CanContinue_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00017AD4 File Offset: 0x00015CD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053250, XrefRangeEnd = 1053251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00017B18 File Offset: 0x00015D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053251, XrefRangeEnd = 1053277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00017B5C File Offset: 0x00015D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053277, XrefRangeEnd = 1053285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveCompletedFileWrites()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_RemoveCompletedFileWrites_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00017BA0 File Offset: 0x00015DA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053285, XrefRangeEnd = 1053292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckFreeDiskSpace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_CheckFreeDiskSpace_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00017BE4 File Offset: 0x00015DE4
		[CallerCount(0)]
		public unsafe bool IsStartDelayComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_IsStartDelayComplete_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00017C34 File Offset: 0x00015E34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053292, XrefRangeEnd = 1053293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsStopTimeReached()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_IsStopTimeReached_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00017C84 File Offset: 0x00015E84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1053294, RefRangeEnd = 1053295, XrefRangeStart = 1053293, XrefRangeEnd = 1053294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetProgress()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetProgress_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00017CD4 File Offset: 0x00015ED4
		[CallerCount(0)]
		public unsafe float GetSecondsPerCaptureFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetSecondsPerCaptureFrame_Protected_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00017D24 File Offset: 0x00015F24
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1053301, RefRangeEnd = 1053306, XrefRangeStart = 1053295, XrefRangeEnd = 1053301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanOutputFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_CanOutputFrame_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00017D74 File Offset: 0x00015F74
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1053307, RefRangeEnd = 1053312, XrefRangeStart = 1053306, XrefRangeEnd = 1053307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TickFrameTimer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_TickFrameTimer_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00017DB8 File Offset: 0x00015FB8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1053312, RefRangeEnd = 1053317, XrefRangeStart = 1053312, XrefRangeEnd = 1053312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenormTimer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_RenormTimer_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00017DFC File Offset: 0x00015FFC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Texture GetPreviewTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_New_Texture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00017E60 File Offset: 0x00016060
		[CallerCount(0)]
		public unsafe virtual Texture GetSideBySideTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_GetSideBySideTexture_Public_Virtual_New_Texture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00017EC4 File Offset: 0x000160C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1053322, RefRangeEnd = 1053326, XrefRangeStart = 1053317, XrefRangeEnd = 1053322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EncodeUnityAudio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_EncodeUnityAudio_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00017F08 File Offset: 0x00016108
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1053334, RefRangeEnd = 1053335, XrefRangeStart = 1053326, XrefRangeEnd = 1053334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EncodeAudio(NativeArray<float> audioData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(audioData));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_EncodeAudio_Public_Void_NativeArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00017F68 File Offset: 0x00016168
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1053348, RefRangeEnd = 1053349, XrefRangeStart = 1053335, XrefRangeEnd = 1053348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EncodeAudio(Il2CppStructArray<float> audioData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_EncodeAudio_Public_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00017FC4 File Offset: 0x000161C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053349, XrefRangeEnd = 1053358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PreUpdateFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_PreUpdateFrame_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00018014 File Offset: 0x00016214
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1053373, RefRangeEnd = 1053382, XrefRangeStart = 1053358, XrefRangeEnd = 1053373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureBase.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00018064 File Offset: 0x00016264
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1053432, RefRangeEnd = 1053434, XrefRangeStart = 1053382, XrefRangeEnd = 1053432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InitialiseSideBySideTransparency(int width, int height, bool screenFlip = false, int antiAliasing = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenFlip;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref antiAliasing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_InitialiseSideBySideTransparency_Protected_Boolean_Int32_Int32_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00018100 File Offset: 0x00016300
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1053453, RefRangeEnd = 1053457, XrefRangeStart = 1053434, XrefRangeEnd = 1053453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTexture UpdateForSideBySideTransparency(Texture sourceTexture, bool screenFlip = false, int antiAliasing = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceTexture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenFlip;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref antiAliasing;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_UpdateForSideBySideTransparency_Protected_RenderTexture_Texture_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00018194 File Offset: 0x00016394
		[CallerCount(0)]
		public unsafe void ResetFPS()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_ResetFPS_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000181D8 File Offset: 0x000163D8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1053458, RefRangeEnd = 1053463, XrefRangeStart = 1053457, XrefRangeEnd = 1053458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFPS()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_UpdateFPS_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001821C File Offset: 0x0001641C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1053463, XrefRangeEnd = 1053470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCameraAntiAliasingLevel(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetCameraAntiAliasingLevel_Protected_Int32_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00018284 File Offset: 0x00016484
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1053478, RefRangeEnd = 1053479, XrefRangeStart = 1053470, XrefRangeEnd = 1053478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetCaptureFileSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetCaptureFileSize_Public_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000182D4 File Offset: 0x000164D4
		[CallerCount(0)]
		public unsafe static void GetResolution(CaptureBase.Resolution res, ref int width, ref int height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref res;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_GetResolution_Public_Static_Void_Resolution_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00018344 File Offset: 0x00016544
		[CallerCount(0)]
		public unsafe static int NextMultipleOf4(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_NextMultipleOf4_Protected_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00018398 File Offset: 0x00016598
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMicrophoneRecordingHint(bool enabled, MicrophoneRecordingOptions options = MicrophoneRecordingOptions.Defaults)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr_SetMicrophoneRecordingHint_Public_Void_Boolean_MicrophoneRecordingOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00018400 File Offset: 0x00016600
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1053554, RefRangeEnd = 1053560, XrefRangeStart = 1053479, XrefRangeEnd = 1053554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureBase.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001844C File Offset: 0x0001664C
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureBase()
		{
			Il2CppClassPointerStore<CaptureBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureBase");
			CaptureBase.NativeFieldInfoPtr_DocEditionsURL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DocEditionsURL");
			CaptureBase.NativeFieldInfoPtr__encoderHintsWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_encoderHintsWindows");
			CaptureBase.NativeFieldInfoPtr__encoderHintsMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_encoderHintsMacOS");
			CaptureBase.NativeFieldInfoPtr__encoderHintsIOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_encoderHintsIOS");
			CaptureBase.NativeFieldInfoPtr__encoderHintsAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_encoderHintsAndroid");
			CaptureBase.NativeFieldInfoPtr__captureKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_captureKey");
			CaptureBase.NativeFieldInfoPtr__isRealTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_isRealTime");
			CaptureBase.NativeFieldInfoPtr__persistAcrossSceneLoads = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_persistAcrossSceneLoads");
			CaptureBase.NativeFieldInfoPtr__startTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_startTrigger");
			CaptureBase.NativeFieldInfoPtr__startDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_startDelay");
			CaptureBase.NativeFieldInfoPtr__startDelaySeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_startDelaySeconds");
			CaptureBase.NativeFieldInfoPtr__stopMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_stopMode");
			CaptureBase.NativeFieldInfoPtr__stopFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_stopFrames");
			CaptureBase.NativeFieldInfoPtr__stopSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_stopSeconds");
			CaptureBase.NativeFieldInfoPtr__pauseCaptureOnAppPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_pauseCaptureOnAppPause");
			CaptureBase.NativeFieldInfoPtr_DefaultVideoCodecPriorityWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultVideoCodecPriorityWindows");
			CaptureBase.NativeFieldInfoPtr_DefaultVideoCodecPriorityMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultVideoCodecPriorityMacOS");
			CaptureBase.NativeFieldInfoPtr_DefaultVideoCodecPriorityAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultVideoCodecPriorityAndroid");
			CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultAudioCodecPriorityWindows");
			CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultAudioCodecPriorityMacOS");
			CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityIOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultAudioCodecPriorityIOS");
			CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultAudioCodecPriorityAndroid");
			CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityWindow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultAudioCaptureDevicePriorityWindow");
			CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultAudioCaptureDevicePriorityMacOS");
			CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityIOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultAudioCaptureDevicePriorityIOS");
			CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultAudioCaptureDevicePriorityAndroid");
			CaptureBase.NativeFieldInfoPtr__videoCodecPriorityWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_videoCodecPriorityWindows");
			CaptureBase.NativeFieldInfoPtr__videoCodecPriorityMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_videoCodecPriorityMacOS");
			CaptureBase.NativeFieldInfoPtr__videoCodecPriorityAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_videoCodecPriorityAndroid");
			CaptureBase.NativeFieldInfoPtr__audioCodecPriorityWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_audioCodecPriorityWindows");
			CaptureBase.NativeFieldInfoPtr__audioCodecPriorityMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_audioCodecPriorityMacOS");
			CaptureBase.NativeFieldInfoPtr__audioCodecPriorityAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_audioCodecPriorityAndroid");
			CaptureBase.NativeFieldInfoPtr__frameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_frameRate");
			CaptureBase.NativeFieldInfoPtr__timelapseScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_timelapseScale");
			CaptureBase.NativeFieldInfoPtr__frameUpdateMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_frameUpdateMode");
			CaptureBase.NativeFieldInfoPtr__downScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_downScale");
			CaptureBase.NativeFieldInfoPtr__maxVideoSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_maxVideoSize");
			CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_forceVideoCodecIndexWindows");
			CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_forceVideoCodecIndexMacOS");
			CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexIOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_forceVideoCodecIndexIOS");
			CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_forceVideoCodecIndexAndroid");
			CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_forceAudioCodecIndexWindows");
			CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_forceAudioCodecIndexMacOS");
			CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexIOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_forceAudioCodecIndexIOS");
			CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_forceAudioCodecIndexAndroid");
			CaptureBase.NativeFieldInfoPtr__flipVertically = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_flipVertically");
			CaptureBase.NativeFieldInfoPtr__forceGpuFlush = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_forceGpuFlush");
			CaptureBase.NativeFieldInfoPtr__useWaitForEndOfFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_useWaitForEndOfFrame");
			CaptureBase.NativeFieldInfoPtr__androidUpdateMediaGallery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_androidUpdateMediaGallery");
			CaptureBase.NativeFieldInfoPtr__androidNoCaptureRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_androidNoCaptureRotation");
			CaptureBase.NativeFieldInfoPtr__logCaptureStartStop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_logCaptureStartStop");
			CaptureBase.NativeFieldInfoPtr__audioCaptureSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_audioCaptureSource");
			CaptureBase.NativeFieldInfoPtr__unityAudioCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_unityAudioCapture");
			CaptureBase.NativeFieldInfoPtr__forceAudioInputDeviceIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_forceAudioInputDeviceIndex");
			CaptureBase.NativeFieldInfoPtr__manualAudioSampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_manualAudioSampleRate");
			CaptureBase.NativeFieldInfoPtr__manualAudioChannelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_manualAudioChannelCount");
			CaptureBase.NativeFieldInfoPtr__outputTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_outputTarget");
			CaptureBase.NativeFieldInfoPtr_DefaultOutputFolderType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultOutputFolderType");
			CaptureBase.NativeFieldInfoPtr_DefaultOutputFolderPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "DefaultOutputFolderPath");
			CaptureBase.NativeFieldInfoPtr__outputFolderType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_outputFolderType");
			CaptureBase.NativeFieldInfoPtr__outputFolderPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_outputFolderPath");
			CaptureBase.NativeFieldInfoPtr__filenamePrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_filenamePrefix");
			CaptureBase.NativeFieldInfoPtr__appendFilenameTimestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_appendFilenameTimestamp");
			CaptureBase.NativeFieldInfoPtr__allowManualFileExtension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_allowManualFileExtension");
			CaptureBase.NativeFieldInfoPtr__filenameExtension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_filenameExtension");
			CaptureBase.NativeFieldInfoPtr__namedPipePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_namedPipePath");
			CaptureBase.NativeFieldInfoPtr__writeOrientationMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_writeOrientationMetadata");
			CaptureBase.NativeFieldInfoPtr__imageSequenceStartFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_imageSequenceStartFrame");
			CaptureBase.NativeFieldInfoPtr__imageSequenceZeroDigits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_imageSequenceZeroDigits");
			CaptureBase.NativeFieldInfoPtr__imageSequenceFormatWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_imageSequenceFormatWindows");
			CaptureBase.NativeFieldInfoPtr__imageSequenceFormatMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_imageSequenceFormatMacOS");
			CaptureBase.NativeFieldInfoPtr__imageSequenceFormatIOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_imageSequenceFormatIOS");
			CaptureBase.NativeFieldInfoPtr__imageSequenceFormatAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_imageSequenceFormatAndroid");
			CaptureBase.NativeFieldInfoPtr__renderResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_renderResolution");
			CaptureBase.NativeFieldInfoPtr__renderSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_renderSize");
			CaptureBase.NativeFieldInfoPtr__renderAntiAliasing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_renderAntiAliasing");
			CaptureBase.NativeFieldInfoPtr__useMotionBlur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_useMotionBlur");
			CaptureBase.NativeFieldInfoPtr__motionBlurSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_motionBlurSamples");
			CaptureBase.NativeFieldInfoPtr__motionBlurCameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_motionBlurCameras");
			CaptureBase.NativeFieldInfoPtr__motionBlur = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_motionBlur");
			CaptureBase.NativeFieldInfoPtr__allowVSyncDisable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_allowVSyncDisable");
			CaptureBase.NativeFieldInfoPtr__supportTextureRecreate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_supportTextureRecreate");
			CaptureBase.NativeFieldInfoPtr__minimumDiskSpaceMB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_minimumDiskSpaceMB");
			CaptureBase.NativeFieldInfoPtr__timelineController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_timelineController");
			CaptureBase.NativeFieldInfoPtr__videoPlayerController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_videoPlayerController");
			CaptureBase.NativeFieldInfoPtr__texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_texture");
			CaptureBase.NativeFieldInfoPtr__handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_handle");
			CaptureBase.NativeFieldInfoPtr__sourceWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_sourceWidth");
			CaptureBase.NativeFieldInfoPtr__sourceHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_sourceHeight");
			CaptureBase.NativeFieldInfoPtr__targetWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_targetWidth");
			CaptureBase.NativeFieldInfoPtr__targetHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_targetHeight");
			CaptureBase.NativeFieldInfoPtr__capturing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_capturing");
			CaptureBase.NativeFieldInfoPtr__paused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_paused");
			CaptureBase.NativeFieldInfoPtr__filePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_filePath");
			CaptureBase.NativeFieldInfoPtr__finalFilePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_finalFilePath");
			CaptureBase.NativeFieldInfoPtr__fileInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_fileInfo");
			CaptureBase.NativeFieldInfoPtr__pixelFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_pixelFormat");
			CaptureBase.NativeFieldInfoPtr__selectedVideoCodec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_selectedVideoCodec");
			CaptureBase.NativeFieldInfoPtr__selectedAudioCodec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_selectedAudioCodec");
			CaptureBase.NativeFieldInfoPtr__selectedAudioInputDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_selectedAudioInputDevice");
			CaptureBase.NativeFieldInfoPtr__oldVSyncCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_oldVSyncCount");
			CaptureBase.NativeFieldInfoPtr__oldFixedDeltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_oldFixedDeltaTime");
			CaptureBase.NativeFieldInfoPtr__isTopDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_isTopDown");
			CaptureBase.NativeFieldInfoPtr__isDirectX11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_isDirectX11");
			CaptureBase.NativeFieldInfoPtr__queuedStartCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_queuedStartCapture");
			CaptureBase.NativeFieldInfoPtr__queuedStopCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_queuedStopCapture");
			CaptureBase.NativeFieldInfoPtr__captureStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_captureStartTime");
			CaptureBase.NativeFieldInfoPtr__capturePrePauseTotalTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_capturePrePauseTotalTime");
			CaptureBase.NativeFieldInfoPtr__timeSinceLastFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_timeSinceLastFrame");
			CaptureBase.NativeFieldInfoPtr__waitForEndOfFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_waitForEndOfFrame");
			CaptureBase.NativeFieldInfoPtr__freeDiskSpaceMB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_freeDiskSpaceMB");
			CaptureBase.NativeFieldInfoPtr__Transparency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_Transparency");
			CaptureBase.NativeFieldInfoPtr__sideBySideTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_sideBySideTexture");
			CaptureBase.NativeFieldInfoPtr__sideBySideMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_sideBySideMaterial");
			CaptureBase.NativeFieldInfoPtr__startDelayTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_startDelayTimer");
			CaptureBase.NativeFieldInfoPtr__startPaused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_startPaused");
			CaptureBase.NativeFieldInfoPtr__beginFinalFileWritingAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_beginFinalFileWritingAction");
			CaptureBase.NativeFieldInfoPtr__completedFileWritingAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_completedFileWritingAction");
			CaptureBase.NativeFieldInfoPtr__pendingFileWrites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_pendingFileWrites");
			CaptureBase.NativeFieldInfoPtr__activeFilePaths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_activeFilePaths");
			CaptureBase.NativeFieldInfoPtr__onCaptureStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_onCaptureStart");
			CaptureBase.NativeFieldInfoPtr__stats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_stats");
			CaptureBase.NativeFieldInfoPtr__isInitialised = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_isInitialised");
			CaptureBase.NativeFieldInfoPtr__isApplicationQuiting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "_isApplicationQuiting");
			CaptureBase.NativeFieldInfoPtr_videoRenderPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, "videoRenderPath");
			CaptureBase.NativeMethodInfoPtr_get_OutputTarget_Public_get_OutputTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663743);
			CaptureBase.NativeMethodInfoPtr_set_OutputTarget_Public_set_Void_OutputTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663744);
			CaptureBase.NativeMethodInfoPtr_get_OutputFolder_Public_get_OutputPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663745);
			CaptureBase.NativeMethodInfoPtr_set_OutputFolder_Public_set_Void_OutputPath_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663746);
			CaptureBase.NativeMethodInfoPtr_get_OutputFolderPath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663747);
			CaptureBase.NativeMethodInfoPtr_set_OutputFolderPath_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663748);
			CaptureBase.NativeMethodInfoPtr_get_FilenamePrefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663749);
			CaptureBase.NativeMethodInfoPtr_set_FilenamePrefix_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663750);
			CaptureBase.NativeMethodInfoPtr_get_AppendFilenameTimestamp_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663751);
			CaptureBase.NativeMethodInfoPtr_set_AppendFilenameTimestamp_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663752);
			CaptureBase.NativeMethodInfoPtr_get_AllowManualFileExtension_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663753);
			CaptureBase.NativeMethodInfoPtr_set_AllowManualFileExtension_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663754);
			CaptureBase.NativeMethodInfoPtr_get_FilenameExtension_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663755);
			CaptureBase.NativeMethodInfoPtr_set_FilenameExtension_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663756);
			CaptureBase.NativeMethodInfoPtr_get_NamedPipePath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663757);
			CaptureBase.NativeMethodInfoPtr_set_NamedPipePath_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663758);
			CaptureBase.NativeMethodInfoPtr_get_WriteOrientationMetadata_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663759);
			CaptureBase.NativeMethodInfoPtr_set_WriteOrientationMetadata_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663760);
			CaptureBase.NativeMethodInfoPtr_get_ImageSequenceStartFrame_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663761);
			CaptureBase.NativeMethodInfoPtr_set_ImageSequenceStartFrame_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663762);
			CaptureBase.NativeMethodInfoPtr_get_ImageSequenceZeroDigits_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663763);
			CaptureBase.NativeMethodInfoPtr_set_ImageSequenceZeroDigits_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663764);
			CaptureBase.NativeMethodInfoPtr_get_UseMotionBlur_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663765);
			CaptureBase.NativeMethodInfoPtr_set_UseMotionBlur_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663766);
			CaptureBase.NativeMethodInfoPtr_get_MotionBlurSamples_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663767);
			CaptureBase.NativeMethodInfoPtr_set_MotionBlurSamples_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663768);
			CaptureBase.NativeMethodInfoPtr_get_MotionBlurCameras_Public_get_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663769);
			CaptureBase.NativeMethodInfoPtr_set_MotionBlurCameras_Public_set_Void_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663770);
			CaptureBase.NativeMethodInfoPtr_get_MotionBlur_Public_get_MotionBlur_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663771);
			CaptureBase.NativeMethodInfoPtr_set_MotionBlur_Public_set_Void_MotionBlur_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663772);
			CaptureBase.NativeMethodInfoPtr_get_Transparency_Public_get_Transparency_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663773);
			CaptureBase.NativeMethodInfoPtr_get_ActiveFilePaths_Public_Static_get_HashSet_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663774);
			CaptureBase.NativeMethodInfoPtr_get_LastFilePath_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663775);
			CaptureBase.NativeMethodInfoPtr_get_OnCaptureStart_Public_get_UnityEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663776);
			CaptureBase.NativeMethodInfoPtr_get_BeginFinalFileWritingAction_Public_get_Action_1_FileWritingHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663777);
			CaptureBase.NativeMethodInfoPtr_set_BeginFinalFileWritingAction_Public_set_Void_Action_1_FileWritingHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663778);
			CaptureBase.NativeMethodInfoPtr_get_CompletedFileWritingAction_Public_get_Action_1_FileWritingHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663779);
			CaptureBase.NativeMethodInfoPtr_set_CompletedFileWritingAction_Public_set_Void_Action_1_FileWritingHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663780);
			CaptureBase.NativeMethodInfoPtr_get_CameraRenderResolution_Public_get_Resolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663781);
			CaptureBase.NativeMethodInfoPtr_set_CameraRenderResolution_Public_set_Void_Resolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663782);
			CaptureBase.NativeMethodInfoPtr_get_CameraRenderCustomResolution_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663783);
			CaptureBase.NativeMethodInfoPtr_set_CameraRenderCustomResolution_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663784);
			CaptureBase.NativeMethodInfoPtr_get_CameraRenderAntiAliasing_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663785);
			CaptureBase.NativeMethodInfoPtr_set_CameraRenderAntiAliasing_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663786);
			CaptureBase.NativeMethodInfoPtr_get_IsRealTime_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663787);
			CaptureBase.NativeMethodInfoPtr_set_IsRealTime_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663788);
			CaptureBase.NativeMethodInfoPtr_get_PersistAcrossSceneLoads_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663789);
			CaptureBase.NativeMethodInfoPtr_set_PersistAcrossSceneLoads_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663790);
			CaptureBase.NativeMethodInfoPtr_get_AudioCaptureSource_Public_get_AudioCaptureSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663791);
			CaptureBase.NativeMethodInfoPtr_set_AudioCaptureSource_Public_set_Void_AudioCaptureSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663792);
			CaptureBase.NativeMethodInfoPtr_get_ManualAudioSampleRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663793);
			CaptureBase.NativeMethodInfoPtr_set_ManualAudioSampleRate_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663794);
			CaptureBase.NativeMethodInfoPtr_get_ManualAudioChannelCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663795);
			CaptureBase.NativeMethodInfoPtr_set_ManualAudioChannelCount_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663796);
			CaptureBase.NativeMethodInfoPtr_get_UnityAudioCapture_Public_get_UnityAudioCapture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663797);
			CaptureBase.NativeMethodInfoPtr_set_UnityAudioCapture_Public_set_Void_UnityAudioCapture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663798);
			CaptureBase.NativeMethodInfoPtr_get_ForceAudioInputDeviceIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663799);
			CaptureBase.NativeMethodInfoPtr_set_ForceAudioInputDeviceIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663800);
			CaptureBase.NativeMethodInfoPtr_get_FrameRate_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663801);
			CaptureBase.NativeMethodInfoPtr_set_FrameRate_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663802);
			CaptureBase.NativeMethodInfoPtr_get_StartTrigger_Public_get_StartTriggerMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663803);
			CaptureBase.NativeMethodInfoPtr_set_StartTrigger_Public_set_Void_StartTriggerMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663804);
			CaptureBase.NativeMethodInfoPtr_get_StartDelay_Public_get_StartDelayMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663805);
			CaptureBase.NativeMethodInfoPtr_set_StartDelay_Public_set_Void_StartDelayMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663806);
			CaptureBase.NativeMethodInfoPtr_get_StartDelaySeconds_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663807);
			CaptureBase.NativeMethodInfoPtr_set_StartDelaySeconds_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663808);
			CaptureBase.NativeMethodInfoPtr_get_StopMode_Public_get_StopMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663809);
			CaptureBase.NativeMethodInfoPtr_set_StopMode_Public_set_Void_StopMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663810);
			CaptureBase.NativeMethodInfoPtr_get_StopAfterFramesElapsed_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663811);
			CaptureBase.NativeMethodInfoPtr_set_StopAfterFramesElapsed_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663812);
			CaptureBase.NativeMethodInfoPtr_get_StopAfterSecondsElapsed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663813);
			CaptureBase.NativeMethodInfoPtr_set_StopAfterSecondsElapsed_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663814);
			CaptureBase.NativeMethodInfoPtr_get_PauseCaptureOnAppPause_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663815);
			CaptureBase.NativeMethodInfoPtr_set_PauseCaptureOnAppPause_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663816);
			CaptureBase.NativeMethodInfoPtr_get_CaptureStats_Public_get_CaptureStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663817);
			CaptureBase.NativeMethodInfoPtr_get_VideoCodecPriorityWindows_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663818);
			CaptureBase.NativeMethodInfoPtr_set_VideoCodecPriorityWindows_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663819);
			CaptureBase.NativeMethodInfoPtr_get_VideoCodecPriorityMacOS_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663820);
			CaptureBase.NativeMethodInfoPtr_set_VideoCodecPriorityMacOS_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663821);
			CaptureBase.NativeMethodInfoPtr_get_AudioCodecPriorityWindows_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663822);
			CaptureBase.NativeMethodInfoPtr_set_AudioCodecPriorityWindows_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663823);
			CaptureBase.NativeMethodInfoPtr_get_AudioCodecPriorityMacOS_Public_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663824);
			CaptureBase.NativeMethodInfoPtr_set_AudioCodecPriorityMacOS_Public_set_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663825);
			CaptureBase.NativeMethodInfoPtr_get_TimelapseScale_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663826);
			CaptureBase.NativeMethodInfoPtr_set_TimelapseScale_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663827);
			CaptureBase.NativeMethodInfoPtr_get_FrameUpdate_Public_get_FrameUpdateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663828);
			CaptureBase.NativeMethodInfoPtr_set_FrameUpdate_Public_set_Void_FrameUpdateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663829);
			CaptureBase.NativeMethodInfoPtr_get_ResolutionDownScale_Public_get_DownScale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663830);
			CaptureBase.NativeMethodInfoPtr_set_ResolutionDownScale_Public_set_Void_DownScale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663831);
			CaptureBase.NativeMethodInfoPtr_get_ResolutionDownscaleCustom_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663832);
			CaptureBase.NativeMethodInfoPtr_set_ResolutionDownscaleCustom_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663833);
			CaptureBase.NativeMethodInfoPtr_get_FlipVertically_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663834);
			CaptureBase.NativeMethodInfoPtr_set_FlipVertically_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663835);
			CaptureBase.NativeMethodInfoPtr_get_UseWaitForEndOfFrame_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663836);
			CaptureBase.NativeMethodInfoPtr_set_UseWaitForEndOfFrame_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663837);
			CaptureBase.NativeMethodInfoPtr_get_LogCaptureStartStop_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663838);
			CaptureBase.NativeMethodInfoPtr_set_LogCaptureStartStop_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663839);
			CaptureBase.NativeMethodInfoPtr_get_AllowOfflineVSyncDisable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663840);
			CaptureBase.NativeMethodInfoPtr_set_AllowOfflineVSyncDisable_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663841);
			CaptureBase.NativeMethodInfoPtr_get_SupportTextureRecreate_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663842);
			CaptureBase.NativeMethodInfoPtr_set_SupportTextureRecreate_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663843);
			CaptureBase.NativeMethodInfoPtr_get_TimelineController_Public_get_TimelineController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663844);
			CaptureBase.NativeMethodInfoPtr_set_TimelineController_Public_set_Void_TimelineController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663845);
			CaptureBase.NativeMethodInfoPtr_get_VideoPlayerController_Public_get_VideoPlayerController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663846);
			CaptureBase.NativeMethodInfoPtr_set_VideoPlayerController_Public_set_Void_VideoPlayerController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663847);
			CaptureBase.NativeMethodInfoPtr_get_SelectedVideoCodec_Public_get_Codec_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663848);
			CaptureBase.NativeMethodInfoPtr_get_SelectedAudioCodec_Public_get_Codec_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663849);
			CaptureBase.NativeMethodInfoPtr_get_SelectedAudioInputDevice_Public_get_Device_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663850);
			CaptureBase.NativeMethodInfoPtr_get_NativeForceVideoCodecIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663851);
			CaptureBase.NativeMethodInfoPtr_set_NativeForceVideoCodecIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663852);
			CaptureBase.NativeMethodInfoPtr_get_NativeForceAudioCodecIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663853);
			CaptureBase.NativeMethodInfoPtr_set_NativeForceAudioCodecIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663854);
			CaptureBase.NativeMethodInfoPtr_get_NativeImageSequenceFormat_Public_get_ImageSequenceFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663855);
			CaptureBase.NativeMethodInfoPtr_set_NativeImageSequenceFormat_Public_set_Void_ImageSequenceFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663856);
			CaptureBase.NativeMethodInfoPtr_GetCurrentPlatform_Protected_Static_Platform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663857);
			CaptureBase.NativeMethodInfoPtr_GetEncoderHints_Public_EncoderHints_Platform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663858);
			CaptureBase.NativeMethodInfoPtr_SetEncoderHints_Public_Void_EncoderHints_Platform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663859);
			CaptureBase.NativeMethodInfoPtr_UpdateMediaGallery_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663860);
			CaptureBase.NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663861);
			CaptureBase.NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663863);
			CaptureBase.NativeMethodInfoPtr_SelectCodec_Private_Static_Boolean_byref_Codec_CodecList_Int32_Il2CppStringArray_MediaApi_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663864);
			CaptureBase.NativeMethodInfoPtr_SelectVideoCodec_Public_Codec_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663865);
			CaptureBase.NativeMethodInfoPtr_SelectAudioCodec_Public_Codec_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663866);
			CaptureBase.NativeMethodInfoPtr_SelectAudioInputDevice_Public_Device_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663867);
			CaptureBase.NativeMethodInfoPtr_GetRecordingResolution_Public_Static_Vector2_Int32_Int32_DownScale_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663868);
			CaptureBase.NativeMethodInfoPtr_SelectRecordingResolution_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663869);
			CaptureBase.NativeMethodInfoPtr_OnDestroy_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663870);
			CaptureBase.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663871);
			CaptureBase.NativeMethodInfoPtr_FreePendingFileWrites_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663872);
			CaptureBase.NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663873);
			CaptureBase.NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663874);
			CaptureBase.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663875);
			CaptureBase.NativeMethodInfoPtr_EncodeTexture_Protected_Void_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663876);
			CaptureBase.NativeMethodInfoPtr_IsUsingUnityAudioComponent_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663877);
			CaptureBase.NativeMethodInfoPtr_IsUsingMotionBlur_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663878);
			CaptureBase.NativeMethodInfoPtr_EncodePointer_Public_Virtual_New_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663879);
			CaptureBase.NativeMethodInfoPtr_IsPrepared_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663880);
			CaptureBase.NativeMethodInfoPtr_IsCapturing_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663881);
			CaptureBase.NativeMethodInfoPtr_IsPaused_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663882);
			CaptureBase.NativeMethodInfoPtr_GetRecordingWidth_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663883);
			CaptureBase.NativeMethodInfoPtr_GetRecordingHeight_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663884);
			CaptureBase.NativeMethodInfoPtr_GenerateTimestampedFilename_Protected_Virtual_New_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663885);
			CaptureBase.NativeMethodInfoPtr_GetFolder_Private_Static_String_OutputPath_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663886);
			CaptureBase.NativeMethodInfoPtr_GenerateFilePath_Private_Static_String_OutputPath_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663887);
			CaptureBase.NativeMethodInfoPtr_HasExtension_Protected_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663888);
			CaptureBase.NativeMethodInfoPtr_GenerateFilename_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663889);
			CaptureBase.NativeMethodInfoPtr_FindOrCreateUnityAudioCapture_Public_UnityAudioCapture_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663890);
			CaptureBase.NativeMethodInfoPtr_ValidateEditionFeatures_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663891);
			CaptureBase.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663892);
			CaptureBase.NativeMethodInfoPtr_QueueStartCapture_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663893);
			CaptureBase.NativeMethodInfoPtr_IsStartCaptureQueued_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663894);
			CaptureBase.NativeMethodInfoPtr_UpdateInjectionOptions_Protected_Void_StereoPacking_SphericalVideoLayout_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663895);
			CaptureBase.NativeMethodInfoPtr_StartCapture_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663896);
			CaptureBase.NativeMethodInfoPtr_PauseCapture_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663897);
			CaptureBase.NativeMethodInfoPtr_ResumeCapture_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663898);
			CaptureBase.NativeMethodInfoPtr_CancelCapture_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663899);
			CaptureBase.NativeMethodInfoPtr_DeleteCapture_Public_Static_Void_OutputTarget_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663900);
			CaptureBase.NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663901);
			CaptureBase.NativeMethodInfoPtr_get_LastFileSaved_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663902);
			CaptureBase.NativeMethodInfoPtr_set_LastFileSaved_Public_Static_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663903);
			CaptureBase.NativeMethodInfoPtr_RenderThreadEvent_Protected_Void_PluginEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663904);
			CaptureBase.NativeMethodInfoPtr_StopCapture_Public_Virtual_New_Void_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663905);
			CaptureBase.NativeMethodInfoPtr_CreatePostOperationsOptions_Private_Static_Options_VideoEncoderHints_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663906);
			CaptureBase.NativeMethodInfoPtr_CanApplyPostOperations_Private_Static_Boolean_String_VideoEncoderHints_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663907);
			CaptureBase.NativeMethodInfoPtr_ApplyPostOperations_Protected_Void_String_VideoEncoderHints_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663908);
			CaptureBase.NativeMethodInfoPtr_ToggleCapture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663909);
			CaptureBase.NativeMethodInfoPtr_IsEnoughDiskSpace_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663910);
			CaptureBase.NativeMethodInfoPtr_CanContinue_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663911);
			CaptureBase.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663912);
			CaptureBase.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663913);
			CaptureBase.NativeMethodInfoPtr_RemoveCompletedFileWrites_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663914);
			CaptureBase.NativeMethodInfoPtr_CheckFreeDiskSpace_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663915);
			CaptureBase.NativeMethodInfoPtr_IsStartDelayComplete_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663916);
			CaptureBase.NativeMethodInfoPtr_IsStopTimeReached_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663917);
			CaptureBase.NativeMethodInfoPtr_GetProgress_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663918);
			CaptureBase.NativeMethodInfoPtr_GetSecondsPerCaptureFrame_Protected_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663919);
			CaptureBase.NativeMethodInfoPtr_CanOutputFrame_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663920);
			CaptureBase.NativeMethodInfoPtr_TickFrameTimer_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663921);
			CaptureBase.NativeMethodInfoPtr_RenormTimer_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663922);
			CaptureBase.NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_New_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663923);
			CaptureBase.NativeMethodInfoPtr_GetSideBySideTexture_Public_Virtual_New_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663924);
			CaptureBase.NativeMethodInfoPtr_EncodeUnityAudio_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663925);
			CaptureBase.NativeMethodInfoPtr_EncodeAudio_Public_Void_NativeArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663926);
			CaptureBase.NativeMethodInfoPtr_EncodeAudio_Public_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663927);
			CaptureBase.NativeMethodInfoPtr_PreUpdateFrame_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663928);
			CaptureBase.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663929);
			CaptureBase.NativeMethodInfoPtr_InitialiseSideBySideTransparency_Protected_Boolean_Int32_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663930);
			CaptureBase.NativeMethodInfoPtr_UpdateForSideBySideTransparency_Protected_RenderTexture_Texture_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663931);
			CaptureBase.NativeMethodInfoPtr_ResetFPS_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663932);
			CaptureBase.NativeMethodInfoPtr_UpdateFPS_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663933);
			CaptureBase.NativeMethodInfoPtr_GetCameraAntiAliasingLevel_Protected_Int32_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663934);
			CaptureBase.NativeMethodInfoPtr_GetCaptureFileSize_Public_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663935);
			CaptureBase.NativeMethodInfoPtr_GetResolution_Public_Static_Void_Resolution_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663936);
			CaptureBase.NativeMethodInfoPtr_NextMultipleOf4_Protected_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663937);
			CaptureBase.NativeMethodInfoPtr_SetMicrophoneRecordingHint_Public_Void_Boolean_MicrophoneRecordingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663938);
			CaptureBase.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureBase>.NativeClassPtr, 100663939);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00002638 File Offset: 0x00000838
		public CaptureBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x00019D88 File Offset: 0x00017F88
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x00019DA8 File Offset: 0x00017FA8
		public unsafe static string DocEditionsURL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DocEditionsURL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DocEditionsURL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x00019DC0 File Offset: 0x00017FC0
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x00019DF4 File Offset: 0x00017FF4
		public unsafe EncoderHints _encoderHintsWindows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__encoderHintsWindows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EncoderHints>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__encoderHintsWindows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00019E1C File Offset: 0x0001801C
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00019E50 File Offset: 0x00018050
		public unsafe EncoderHints _encoderHintsMacOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__encoderHintsMacOS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EncoderHints>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__encoderHintsMacOS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00019E78 File Offset: 0x00018078
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x00019EAC File Offset: 0x000180AC
		public unsafe EncoderHints _encoderHintsIOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__encoderHintsIOS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EncoderHints>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__encoderHintsIOS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00019ED4 File Offset: 0x000180D4
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x00019F08 File Offset: 0x00018108
		public unsafe EncoderHints _encoderHintsAndroid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__encoderHintsAndroid);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EncoderHints>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__encoderHintsAndroid), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x00019F30 File Offset: 0x00018130
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x00019F58 File Offset: 0x00018158
		public unsafe KeyCode _captureKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__captureKey);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__captureKey)) = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x00019F7C File Offset: 0x0001817C
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x00019FA4 File Offset: 0x000181A4
		public unsafe bool _isRealTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__isRealTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__isRealTime)) = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x00019FC8 File Offset: 0x000181C8
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x00019FF0 File Offset: 0x000181F0
		public unsafe bool _persistAcrossSceneLoads
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__persistAcrossSceneLoads);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__persistAcrossSceneLoads)) = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0001A014 File Offset: 0x00018214
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0001A03C File Offset: 0x0001823C
		public unsafe StartTriggerMode _startTrigger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__startTrigger);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__startTrigger)) = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0001A060 File Offset: 0x00018260
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x0001A088 File Offset: 0x00018288
		public unsafe StartDelayMode _startDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__startDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__startDelay)) = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0001A0AC File Offset: 0x000182AC
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0001A0D4 File Offset: 0x000182D4
		public unsafe float _startDelaySeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__startDelaySeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__startDelaySeconds)) = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0001A0F8 File Offset: 0x000182F8
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0001A120 File Offset: 0x00018320
		public unsafe StopMode _stopMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__stopMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__stopMode)) = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0001A144 File Offset: 0x00018344
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0001A16C File Offset: 0x0001836C
		public unsafe int _stopFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__stopFrames);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__stopFrames)) = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0001A190 File Offset: 0x00018390
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0001A1B8 File Offset: 0x000183B8
		public unsafe float _stopSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__stopSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__stopSeconds)) = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0001A1DC File Offset: 0x000183DC
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0001A204 File Offset: 0x00018404
		public unsafe bool _pauseCaptureOnAppPause
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__pauseCaptureOnAppPause);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__pauseCaptureOnAppPause)) = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0001A228 File Offset: 0x00018428
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x0001A253 File Offset: 0x00018453
		public unsafe static Il2CppStringArray DefaultVideoCodecPriorityWindows
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultVideoCodecPriorityWindows, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultVideoCodecPriorityWindows, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0001A268 File Offset: 0x00018468
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x0001A293 File Offset: 0x00018493
		public unsafe static Il2CppStringArray DefaultVideoCodecPriorityMacOS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultVideoCodecPriorityMacOS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultVideoCodecPriorityMacOS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0001A2A8 File Offset: 0x000184A8
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x0001A2D3 File Offset: 0x000184D3
		public unsafe static Il2CppStringArray DefaultVideoCodecPriorityAndroid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultVideoCodecPriorityAndroid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultVideoCodecPriorityAndroid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0001A2E8 File Offset: 0x000184E8
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0001A313 File Offset: 0x00018513
		public unsafe static Il2CppStringArray DefaultAudioCodecPriorityWindows
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityWindows, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityWindows, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0001A328 File Offset: 0x00018528
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0001A353 File Offset: 0x00018553
		public unsafe static Il2CppStringArray DefaultAudioCodecPriorityMacOS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityMacOS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityMacOS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0001A368 File Offset: 0x00018568
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0001A393 File Offset: 0x00018593
		public unsafe static Il2CppStringArray DefaultAudioCodecPriorityIOS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityIOS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityIOS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001A3A8 File Offset: 0x000185A8
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0001A3D3 File Offset: 0x000185D3
		public unsafe static Il2CppStringArray DefaultAudioCodecPriorityAndroid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityAndroid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCodecPriorityAndroid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001A3E8 File Offset: 0x000185E8
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0001A413 File Offset: 0x00018613
		public unsafe static Il2CppStringArray DefaultAudioCaptureDevicePriorityWindow
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityWindow, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityWindow, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001A428 File Offset: 0x00018628
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0001A453 File Offset: 0x00018653
		public unsafe static Il2CppStringArray DefaultAudioCaptureDevicePriorityMacOS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityMacOS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityMacOS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001A468 File Offset: 0x00018668
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x0001A493 File Offset: 0x00018693
		public unsafe static Il2CppStringArray DefaultAudioCaptureDevicePriorityIOS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityIOS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityIOS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x0001A4A8 File Offset: 0x000186A8
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x0001A4D3 File Offset: 0x000186D3
		public unsafe static Il2CppStringArray DefaultAudioCaptureDevicePriorityAndroid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityAndroid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityAndroid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0001A4E8 File Offset: 0x000186E8
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x0001A51C File Offset: 0x0001871C
		public unsafe Il2CppStringArray _videoCodecPriorityWindows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__videoCodecPriorityWindows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__videoCodecPriorityWindows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001A544 File Offset: 0x00018744
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0001A578 File Offset: 0x00018778
		public unsafe Il2CppStringArray _videoCodecPriorityMacOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__videoCodecPriorityMacOS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__videoCodecPriorityMacOS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0001A5A0 File Offset: 0x000187A0
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x0001A5D4 File Offset: 0x000187D4
		public unsafe Il2CppStringArray _videoCodecPriorityAndroid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__videoCodecPriorityAndroid);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__videoCodecPriorityAndroid), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0001A5FC File Offset: 0x000187FC
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x0001A630 File Offset: 0x00018830
		public unsafe Il2CppStringArray _audioCodecPriorityWindows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__audioCodecPriorityWindows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__audioCodecPriorityWindows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0001A658 File Offset: 0x00018858
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x0001A68C File Offset: 0x0001888C
		public unsafe Il2CppStringArray _audioCodecPriorityMacOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__audioCodecPriorityMacOS);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__audioCodecPriorityMacOS), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0001A6B4 File Offset: 0x000188B4
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0001A6E8 File Offset: 0x000188E8
		public unsafe Il2CppStringArray _audioCodecPriorityAndroid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__audioCodecPriorityAndroid);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__audioCodecPriorityAndroid), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0001A710 File Offset: 0x00018910
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x0001A738 File Offset: 0x00018938
		public unsafe float _frameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__frameRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__frameRate)) = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0001A75C File Offset: 0x0001895C
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x0001A784 File Offset: 0x00018984
		public unsafe int _timelapseScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__timelapseScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__timelapseScale)) = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0001A7A8 File Offset: 0x000189A8
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x0001A7D0 File Offset: 0x000189D0
		public unsafe CaptureBase.FrameUpdateMode _frameUpdateMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__frameUpdateMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__frameUpdateMode)) = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001A7F4 File Offset: 0x000189F4
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x0001A81C File Offset: 0x00018A1C
		public unsafe CaptureBase.DownScale _downScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__downScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__downScale)) = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0001A840 File Offset: 0x00018A40
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x0001A868 File Offset: 0x00018A68
		public unsafe Vector2 _maxVideoSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__maxVideoSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__maxVideoSize)) = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0001A88C File Offset: 0x00018A8C
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0001A8B4 File Offset: 0x00018AB4
		public unsafe int _forceVideoCodecIndexWindows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexWindows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexWindows)) = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0001A8D8 File Offset: 0x00018AD8
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0001A900 File Offset: 0x00018B00
		public unsafe int _forceVideoCodecIndexMacOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexMacOS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexMacOS)) = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001A924 File Offset: 0x00018B24
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0001A94C File Offset: 0x00018B4C
		public unsafe int _forceVideoCodecIndexIOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexIOS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexIOS)) = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001A970 File Offset: 0x00018B70
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0001A998 File Offset: 0x00018B98
		public unsafe int _forceVideoCodecIndexAndroid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexAndroid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceVideoCodecIndexAndroid)) = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0001A9BC File Offset: 0x00018BBC
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x0001A9E4 File Offset: 0x00018BE4
		public unsafe int _forceAudioCodecIndexWindows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexWindows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexWindows)) = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0001AA08 File Offset: 0x00018C08
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x0001AA30 File Offset: 0x00018C30
		public unsafe int _forceAudioCodecIndexMacOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexMacOS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexMacOS)) = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001AA54 File Offset: 0x00018C54
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0001AA7C File Offset: 0x00018C7C
		public unsafe int _forceAudioCodecIndexIOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexIOS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexIOS)) = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0001AAA0 File Offset: 0x00018CA0
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0001AAC8 File Offset: 0x00018CC8
		public unsafe int _forceAudioCodecIndexAndroid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexAndroid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceAudioCodecIndexAndroid)) = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x0001AAEC File Offset: 0x00018CEC
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x0001AB14 File Offset: 0x00018D14
		public unsafe bool _flipVertically
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__flipVertically);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__flipVertically)) = value;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0001AB38 File Offset: 0x00018D38
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x0001AB60 File Offset: 0x00018D60
		public unsafe bool _forceGpuFlush
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceGpuFlush);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceGpuFlush)) = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0001AB84 File Offset: 0x00018D84
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x0001ABAC File Offset: 0x00018DAC
		public unsafe bool _useWaitForEndOfFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__useWaitForEndOfFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__useWaitForEndOfFrame)) = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0001ABD0 File Offset: 0x00018DD0
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x0001ABF8 File Offset: 0x00018DF8
		public unsafe bool _androidUpdateMediaGallery
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__androidUpdateMediaGallery);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__androidUpdateMediaGallery)) = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001AC1C File Offset: 0x00018E1C
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x0001AC44 File Offset: 0x00018E44
		public unsafe bool _androidNoCaptureRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__androidNoCaptureRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__androidNoCaptureRotation)) = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0001AC68 File Offset: 0x00018E68
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0001AC90 File Offset: 0x00018E90
		public unsafe bool _logCaptureStartStop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__logCaptureStartStop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__logCaptureStartStop)) = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0001ACB4 File Offset: 0x00018EB4
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0001ACDC File Offset: 0x00018EDC
		public unsafe AudioCaptureSource _audioCaptureSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__audioCaptureSource);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__audioCaptureSource)) = value;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0001AD00 File Offset: 0x00018F00
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0001AD34 File Offset: 0x00018F34
		public unsafe UnityAudioCapture _unityAudioCapture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__unityAudioCapture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAudioCapture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__unityAudioCapture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0001AD5C File Offset: 0x00018F5C
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x0001AD84 File Offset: 0x00018F84
		public unsafe int _forceAudioInputDeviceIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceAudioInputDeviceIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__forceAudioInputDeviceIndex)) = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0001ADA8 File Offset: 0x00018FA8
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x0001ADD0 File Offset: 0x00018FD0
		public unsafe int _manualAudioSampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__manualAudioSampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__manualAudioSampleRate)) = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0001ADF4 File Offset: 0x00018FF4
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x0001AE1C File Offset: 0x0001901C
		public unsafe int _manualAudioChannelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__manualAudioChannelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__manualAudioChannelCount)) = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0001AE40 File Offset: 0x00019040
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x0001AE68 File Offset: 0x00019068
		public unsafe OutputTarget _outputTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__outputTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__outputTarget)) = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0001AE8C File Offset: 0x0001908C
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x0001AEAA File Offset: 0x000190AA
		public unsafe static CaptureBase.OutputPath DefaultOutputFolderType
		{
			get
			{
				CaptureBase.OutputPath outputPath;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultOutputFolderType, (void*)(&outputPath));
				return outputPath;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultOutputFolderType, (void*)(&value));
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0001AEBC File Offset: 0x000190BC
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x0001AEDC File Offset: 0x000190DC
		public unsafe static string DefaultOutputFolderPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr_DefaultOutputFolderPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr_DefaultOutputFolderPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001AEF4 File Offset: 0x000190F4
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x0001AF1C File Offset: 0x0001911C
		public unsafe CaptureBase.OutputPath _outputFolderType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__outputFolderType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__outputFolderType)) = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0001AF40 File Offset: 0x00019140
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x0001AF69 File Offset: 0x00019169
		public unsafe string _outputFolderPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__outputFolderPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__outputFolderPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0001AF90 File Offset: 0x00019190
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x0001AFB9 File Offset: 0x000191B9
		public unsafe string _filenamePrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__filenamePrefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__filenamePrefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0001AFE0 File Offset: 0x000191E0
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x0001B008 File Offset: 0x00019208
		public unsafe bool _appendFilenameTimestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__appendFilenameTimestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__appendFilenameTimestamp)) = value;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0001B02C File Offset: 0x0001922C
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x0001B054 File Offset: 0x00019254
		public unsafe bool _allowManualFileExtension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__allowManualFileExtension);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__allowManualFileExtension)) = value;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0001B078 File Offset: 0x00019278
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x0001B0A1 File Offset: 0x000192A1
		public unsafe string _filenameExtension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__filenameExtension);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__filenameExtension), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x0001B0C8 File Offset: 0x000192C8
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x0001B0F1 File Offset: 0x000192F1
		public unsafe string _namedPipePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__namedPipePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__namedPipePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x0001B118 File Offset: 0x00019318
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x0001B140 File Offset: 0x00019340
		public unsafe bool _writeOrientationMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__writeOrientationMetadata);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__writeOrientationMetadata)) = value;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x0001B164 File Offset: 0x00019364
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x0001B18C File Offset: 0x0001938C
		public unsafe int _imageSequenceStartFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceStartFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceStartFrame)) = value;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0001B1B0 File Offset: 0x000193B0
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x0001B1D8 File Offset: 0x000193D8
		public unsafe int _imageSequenceZeroDigits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceZeroDigits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceZeroDigits)) = value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0001B1FC File Offset: 0x000193FC
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x0001B224 File Offset: 0x00019424
		public unsafe ImageSequenceFormat _imageSequenceFormatWindows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceFormatWindows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceFormatWindows)) = value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x0001B248 File Offset: 0x00019448
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x0001B270 File Offset: 0x00019470
		public unsafe ImageSequenceFormat _imageSequenceFormatMacOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceFormatMacOS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceFormatMacOS)) = value;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0001B294 File Offset: 0x00019494
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x0001B2BC File Offset: 0x000194BC
		public unsafe ImageSequenceFormat _imageSequenceFormatIOS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceFormatIOS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceFormatIOS)) = value;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0001B2E0 File Offset: 0x000194E0
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x0001B308 File Offset: 0x00019508
		public unsafe ImageSequenceFormat _imageSequenceFormatAndroid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceFormatAndroid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__imageSequenceFormatAndroid)) = value;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0001B32C File Offset: 0x0001952C
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0001B354 File Offset: 0x00019554
		public unsafe CaptureBase.Resolution _renderResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__renderResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__renderResolution)) = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0001B378 File Offset: 0x00019578
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0001B3A0 File Offset: 0x000195A0
		public unsafe Vector2 _renderSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__renderSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__renderSize)) = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0001B3C4 File Offset: 0x000195C4
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x0001B3EC File Offset: 0x000195EC
		public unsafe int _renderAntiAliasing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__renderAntiAliasing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__renderAntiAliasing)) = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0001B410 File Offset: 0x00019610
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x0001B438 File Offset: 0x00019638
		public unsafe bool _useMotionBlur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__useMotionBlur);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__useMotionBlur)) = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0001B45C File Offset: 0x0001965C
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x0001B484 File Offset: 0x00019684
		public unsafe int _motionBlurSamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__motionBlurSamples);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__motionBlurSamples)) = value;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x0001B4A8 File Offset: 0x000196A8
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x0001B4DC File Offset: 0x000196DC
		public unsafe Il2CppReferenceArray<Camera> _motionBlurCameras
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__motionBlurCameras);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Camera>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__motionBlurCameras), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0001B504 File Offset: 0x00019704
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x0001B538 File Offset: 0x00019738
		public unsafe MotionBlur _motionBlur
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__motionBlur);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MotionBlur>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__motionBlur), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0001B560 File Offset: 0x00019760
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x0001B588 File Offset: 0x00019788
		public unsafe bool _allowVSyncDisable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__allowVSyncDisable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__allowVSyncDisable)) = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0001B5AC File Offset: 0x000197AC
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x0001B5D4 File Offset: 0x000197D4
		public unsafe bool _supportTextureRecreate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__supportTextureRecreate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__supportTextureRecreate)) = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0001B5F8 File Offset: 0x000197F8
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x0001B620 File Offset: 0x00019820
		public unsafe int _minimumDiskSpaceMB
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__minimumDiskSpaceMB);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__minimumDiskSpaceMB)) = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0001B644 File Offset: 0x00019844
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0001B678 File Offset: 0x00019878
		public unsafe TimelineController _timelineController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__timelineController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimelineController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__timelineController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x0001B6A0 File Offset: 0x000198A0
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x0001B6D4 File Offset: 0x000198D4
		public unsafe VideoPlayerController _videoPlayerController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__videoPlayerController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayerController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__videoPlayerController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0001B6FC File Offset: 0x000198FC
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x0001B730 File Offset: 0x00019930
		public unsafe Texture2D _texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0001B758 File Offset: 0x00019958
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x0001B780 File Offset: 0x00019980
		public unsafe int _handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__handle)) = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0001B7A4 File Offset: 0x000199A4
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0001B7CC File Offset: 0x000199CC
		public unsafe int _sourceWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__sourceWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__sourceWidth)) = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x0001B7F0 File Offset: 0x000199F0
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x0001B818 File Offset: 0x00019A18
		public unsafe int _sourceHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__sourceHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__sourceHeight)) = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001B83C File Offset: 0x00019A3C
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0001B864 File Offset: 0x00019A64
		public unsafe int _targetWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__targetWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__targetWidth)) = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0001B888 File Offset: 0x00019A88
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x0001B8B0 File Offset: 0x00019AB0
		public unsafe int _targetHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__targetHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__targetHeight)) = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0001B8D4 File Offset: 0x00019AD4
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x0001B8FC File Offset: 0x00019AFC
		public unsafe bool _capturing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__capturing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__capturing)) = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0001B920 File Offset: 0x00019B20
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x0001B948 File Offset: 0x00019B48
		public unsafe bool _paused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__paused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__paused)) = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0001B96C File Offset: 0x00019B6C
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x0001B995 File Offset: 0x00019B95
		public unsafe string _filePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__filePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__filePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0001B9BC File Offset: 0x00019BBC
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x0001B9E5 File Offset: 0x00019BE5
		public unsafe string _finalFilePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__finalFilePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__finalFilePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001BA0C File Offset: 0x00019C0C
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x0001BA40 File Offset: 0x00019C40
		public unsafe FileInfo _fileInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__fileInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__fileInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0001BA68 File Offset: 0x00019C68
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x0001BA90 File Offset: 0x00019C90
		public unsafe NativePlugin.PixelFormat _pixelFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__pixelFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__pixelFormat)) = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0001BAB4 File Offset: 0x00019CB4
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x0001BAE8 File Offset: 0x00019CE8
		public unsafe Codec _selectedVideoCodec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__selectedVideoCodec);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Codec>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__selectedVideoCodec), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0001BB10 File Offset: 0x00019D10
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x0001BB44 File Offset: 0x00019D44
		public unsafe Codec _selectedAudioCodec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__selectedAudioCodec);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Codec>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__selectedAudioCodec), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0001BB6C File Offset: 0x00019D6C
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0001BBA0 File Offset: 0x00019DA0
		public unsafe Device _selectedAudioInputDevice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__selectedAudioInputDevice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Device>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__selectedAudioInputDevice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x0001BBC8 File Offset: 0x00019DC8
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x0001BBF0 File Offset: 0x00019DF0
		public unsafe int _oldVSyncCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__oldVSyncCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__oldVSyncCount)) = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0001BC14 File Offset: 0x00019E14
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x0001BC3C File Offset: 0x00019E3C
		public unsafe float _oldFixedDeltaTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__oldFixedDeltaTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__oldFixedDeltaTime)) = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0001BC60 File Offset: 0x00019E60
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x0001BC88 File Offset: 0x00019E88
		public unsafe bool _isTopDown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__isTopDown);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__isTopDown)) = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001BCAC File Offset: 0x00019EAC
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0001BCD4 File Offset: 0x00019ED4
		public unsafe bool _isDirectX11
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__isDirectX11);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__isDirectX11)) = value;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001BCF8 File Offset: 0x00019EF8
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x0001BD20 File Offset: 0x00019F20
		public unsafe bool _queuedStartCapture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__queuedStartCapture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__queuedStartCapture)) = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0001BD44 File Offset: 0x00019F44
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x0001BD6C File Offset: 0x00019F6C
		public unsafe bool _queuedStopCapture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__queuedStopCapture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__queuedStopCapture)) = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0001BD90 File Offset: 0x00019F90
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x0001BDB8 File Offset: 0x00019FB8
		public unsafe float _captureStartTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__captureStartTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__captureStartTime)) = value;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0001BDDC File Offset: 0x00019FDC
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x0001BE04 File Offset: 0x0001A004
		public unsafe float _capturePrePauseTotalTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__capturePrePauseTotalTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__capturePrePauseTotalTime)) = value;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001BE28 File Offset: 0x0001A028
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x0001BE50 File Offset: 0x0001A050
		public unsafe float _timeSinceLastFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__timeSinceLastFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__timeSinceLastFrame)) = value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001BE74 File Offset: 0x0001A074
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0001BEA8 File Offset: 0x0001A0A8
		public unsafe YieldInstruction _waitForEndOfFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__waitForEndOfFrame);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<YieldInstruction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__waitForEndOfFrame), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001BED0 File Offset: 0x0001A0D0
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x0001BEF8 File Offset: 0x0001A0F8
		public unsafe long _freeDiskSpaceMB
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__freeDiskSpaceMB);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__freeDiskSpaceMB)) = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0001BF1C File Offset: 0x0001A11C
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x0001BF44 File Offset: 0x0001A144
		public unsafe Transparency _Transparency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__Transparency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__Transparency)) = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001BF68 File Offset: 0x0001A168
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x0001BF9C File Offset: 0x0001A19C
		public unsafe RenderTexture _sideBySideTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__sideBySideTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__sideBySideTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0001BFC4 File Offset: 0x0001A1C4
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x0001BFF8 File Offset: 0x0001A1F8
		public unsafe Material _sideBySideMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__sideBySideMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__sideBySideMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0001C020 File Offset: 0x0001A220
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0001C048 File Offset: 0x0001A248
		public unsafe float _startDelayTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__startDelayTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__startDelayTimer)) = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001C06C File Offset: 0x0001A26C
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x0001C094 File Offset: 0x0001A294
		public unsafe bool _startPaused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__startPaused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__startPaused)) = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001C0B8 File Offset: 0x0001A2B8
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x0001C0EC File Offset: 0x0001A2EC
		public unsafe Action<FileWritingHandler> _beginFinalFileWritingAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__beginFinalFileWritingAction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<FileWritingHandler>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__beginFinalFileWritingAction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x0001C114 File Offset: 0x0001A314
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x0001C148 File Offset: 0x0001A348
		public unsafe Action<FileWritingHandler> _completedFileWritingAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__completedFileWritingAction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<FileWritingHandler>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__completedFileWritingAction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0001C170 File Offset: 0x0001A370
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x0001C1A4 File Offset: 0x0001A3A4
		public unsafe List<FileWritingHandler> _pendingFileWrites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__pendingFileWrites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<FileWritingHandler>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__pendingFileWrites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x0001C1CC File Offset: 0x0001A3CC
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0001C1F7 File Offset: 0x0001A3F7
		public unsafe static HashSet<string> _activeFilePaths
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr__activeFilePaths, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr__activeFilePaths, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0001C20C File Offset: 0x0001A40C
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x0001C240 File Offset: 0x0001A440
		public unsafe UnityEvent _onCaptureStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__onCaptureStart);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__onCaptureStart), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0001C268 File Offset: 0x0001A468
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x0001C29C File Offset: 0x0001A49C
		public unsafe CaptureStats _stats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__stats);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureStats>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr__stats), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0001C2C4 File Offset: 0x0001A4C4
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x0001C2E2 File Offset: 0x0001A4E2
		public unsafe static bool _isInitialised
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr__isInitialised, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr__isInitialised, (void*)(&value));
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0001C2F4 File Offset: 0x0001A4F4
		// (set) Token: 0x060005C8 RID: 1480 RVA: 0x0001C312 File Offset: 0x0001A512
		public unsafe static bool _isApplicationQuiting
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(CaptureBase.NativeFieldInfoPtr__isApplicationQuiting, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureBase.NativeFieldInfoPtr__isApplicationQuiting, (void*)(&value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0001C324 File Offset: 0x0001A524
		// (set) Token: 0x060005CA RID: 1482 RVA: 0x0001C34D File Offset: 0x0001A54D
		public unsafe string videoRenderPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr_videoRenderPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureBase.NativeFieldInfoPtr_videoRenderPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeFieldInfoPtr_DocEditionsURL;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeFieldInfoPtr__encoderHintsWindows;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeFieldInfoPtr__encoderHintsMacOS;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeFieldInfoPtr__encoderHintsIOS;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeFieldInfoPtr__encoderHintsAndroid;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeFieldInfoPtr__captureKey;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeFieldInfoPtr__isRealTime;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeFieldInfoPtr__persistAcrossSceneLoads;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeFieldInfoPtr__startTrigger;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeFieldInfoPtr__startDelay;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeFieldInfoPtr__startDelaySeconds;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeFieldInfoPtr__stopMode;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeFieldInfoPtr__stopFrames;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeFieldInfoPtr__stopSeconds;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeFieldInfoPtr__pauseCaptureOnAppPause;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeFieldInfoPtr_DefaultVideoCodecPriorityWindows;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeFieldInfoPtr_DefaultVideoCodecPriorityMacOS;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeFieldInfoPtr_DefaultVideoCodecPriorityAndroid;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeFieldInfoPtr_DefaultAudioCodecPriorityWindows;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeFieldInfoPtr_DefaultAudioCodecPriorityMacOS;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeFieldInfoPtr_DefaultAudioCodecPriorityIOS;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeFieldInfoPtr_DefaultAudioCodecPriorityAndroid;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityWindow;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityMacOS;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityIOS;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeFieldInfoPtr_DefaultAudioCaptureDevicePriorityAndroid;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeFieldInfoPtr__videoCodecPriorityWindows;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeFieldInfoPtr__videoCodecPriorityMacOS;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeFieldInfoPtr__videoCodecPriorityAndroid;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeFieldInfoPtr__audioCodecPriorityWindows;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeFieldInfoPtr__audioCodecPriorityMacOS;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeFieldInfoPtr__audioCodecPriorityAndroid;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeFieldInfoPtr__frameRate;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeFieldInfoPtr__timelapseScale;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeFieldInfoPtr__frameUpdateMode;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeFieldInfoPtr__downScale;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeFieldInfoPtr__maxVideoSize;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeFieldInfoPtr__forceVideoCodecIndexWindows;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeFieldInfoPtr__forceVideoCodecIndexMacOS;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeFieldInfoPtr__forceVideoCodecIndexIOS;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeFieldInfoPtr__forceVideoCodecIndexAndroid;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeFieldInfoPtr__forceAudioCodecIndexWindows;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeFieldInfoPtr__forceAudioCodecIndexMacOS;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeFieldInfoPtr__forceAudioCodecIndexIOS;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeFieldInfoPtr__forceAudioCodecIndexAndroid;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeFieldInfoPtr__flipVertically;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeFieldInfoPtr__forceGpuFlush;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeFieldInfoPtr__useWaitForEndOfFrame;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeFieldInfoPtr__androidUpdateMediaGallery;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeFieldInfoPtr__androidNoCaptureRotation;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeFieldInfoPtr__logCaptureStartStop;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeFieldInfoPtr__audioCaptureSource;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeFieldInfoPtr__unityAudioCapture;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeFieldInfoPtr__forceAudioInputDeviceIndex;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeFieldInfoPtr__manualAudioSampleRate;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeFieldInfoPtr__manualAudioChannelCount;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeFieldInfoPtr__outputTarget;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeFieldInfoPtr_DefaultOutputFolderType;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeFieldInfoPtr_DefaultOutputFolderPath;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeFieldInfoPtr__outputFolderType;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeFieldInfoPtr__outputFolderPath;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeFieldInfoPtr__filenamePrefix;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeFieldInfoPtr__appendFilenameTimestamp;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeFieldInfoPtr__allowManualFileExtension;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeFieldInfoPtr__filenameExtension;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeFieldInfoPtr__namedPipePath;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeFieldInfoPtr__writeOrientationMetadata;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeFieldInfoPtr__imageSequenceStartFrame;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeFieldInfoPtr__imageSequenceZeroDigits;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeFieldInfoPtr__imageSequenceFormatWindows;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeFieldInfoPtr__imageSequenceFormatMacOS;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeFieldInfoPtr__imageSequenceFormatIOS;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeFieldInfoPtr__imageSequenceFormatAndroid;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeFieldInfoPtr__renderResolution;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeFieldInfoPtr__renderSize;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeFieldInfoPtr__renderAntiAliasing;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeFieldInfoPtr__useMotionBlur;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeFieldInfoPtr__motionBlurSamples;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeFieldInfoPtr__motionBlurCameras;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeFieldInfoPtr__motionBlur;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeFieldInfoPtr__allowVSyncDisable;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeFieldInfoPtr__supportTextureRecreate;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeFieldInfoPtr__minimumDiskSpaceMB;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeFieldInfoPtr__timelineController;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeFieldInfoPtr__videoPlayerController;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeFieldInfoPtr__texture;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeFieldInfoPtr__handle;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeFieldInfoPtr__sourceWidth;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeFieldInfoPtr__sourceHeight;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeFieldInfoPtr__targetWidth;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeFieldInfoPtr__targetHeight;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeFieldInfoPtr__capturing;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeFieldInfoPtr__paused;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeFieldInfoPtr__filePath;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeFieldInfoPtr__finalFilePath;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeFieldInfoPtr__fileInfo;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeFieldInfoPtr__pixelFormat;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeFieldInfoPtr__selectedVideoCodec;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeFieldInfoPtr__selectedAudioCodec;

		// Token: 0x04000370 RID: 880
		private static readonly IntPtr NativeFieldInfoPtr__selectedAudioInputDevice;

		// Token: 0x04000371 RID: 881
		private static readonly IntPtr NativeFieldInfoPtr__oldVSyncCount;

		// Token: 0x04000372 RID: 882
		private static readonly IntPtr NativeFieldInfoPtr__oldFixedDeltaTime;

		// Token: 0x04000373 RID: 883
		private static readonly IntPtr NativeFieldInfoPtr__isTopDown;

		// Token: 0x04000374 RID: 884
		private static readonly IntPtr NativeFieldInfoPtr__isDirectX11;

		// Token: 0x04000375 RID: 885
		private static readonly IntPtr NativeFieldInfoPtr__queuedStartCapture;

		// Token: 0x04000376 RID: 886
		private static readonly IntPtr NativeFieldInfoPtr__queuedStopCapture;

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeFieldInfoPtr__captureStartTime;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeFieldInfoPtr__capturePrePauseTotalTime;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeFieldInfoPtr__timeSinceLastFrame;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeFieldInfoPtr__waitForEndOfFrame;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeFieldInfoPtr__freeDiskSpaceMB;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeFieldInfoPtr__Transparency;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeFieldInfoPtr__sideBySideTexture;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeFieldInfoPtr__sideBySideMaterial;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeFieldInfoPtr__startDelayTimer;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeFieldInfoPtr__startPaused;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeFieldInfoPtr__beginFinalFileWritingAction;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr__completedFileWritingAction;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeFieldInfoPtr__pendingFileWrites;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeFieldInfoPtr__activeFilePaths;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeFieldInfoPtr__onCaptureStart;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeFieldInfoPtr__stats;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeFieldInfoPtr__isInitialised;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeFieldInfoPtr__isApplicationQuiting;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeFieldInfoPtr_videoRenderPath;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr_get_OutputTarget_Public_get_OutputTarget_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_set_OutputTarget_Public_set_Void_OutputTarget_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_get_OutputFolder_Public_get_OutputPath_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_set_OutputFolder_Public_set_Void_OutputPath_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_get_OutputFolderPath_Public_get_String_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_set_OutputFolderPath_Public_set_Void_String_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_get_FilenamePrefix_Public_get_String_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_set_FilenamePrefix_Public_set_Void_String_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_get_AppendFilenameTimestamp_Public_get_Boolean_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_set_AppendFilenameTimestamp_Public_set_Void_Boolean_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowManualFileExtension_Public_get_Boolean_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_set_AllowManualFileExtension_Public_set_Void_Boolean_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_get_FilenameExtension_Public_get_String_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_set_FilenameExtension_Public_set_Void_String_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_get_NamedPipePath_Public_get_String_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_set_NamedPipePath_Public_set_Void_String_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_get_WriteOrientationMetadata_Public_get_Boolean_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_set_WriteOrientationMetadata_Public_set_Void_Boolean_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_get_ImageSequenceStartFrame_Public_get_Int32_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_set_ImageSequenceStartFrame_Public_set_Void_Int32_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_get_ImageSequenceZeroDigits_Public_get_Int32_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_set_ImageSequenceZeroDigits_Public_set_Void_Int32_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_get_UseMotionBlur_Public_get_Boolean_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_set_UseMotionBlur_Public_set_Void_Boolean_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_get_MotionBlurSamples_Public_get_Int32_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_set_MotionBlurSamples_Public_set_Void_Int32_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_get_MotionBlurCameras_Public_get_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_set_MotionBlurCameras_Public_set_Void_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_get_MotionBlur_Public_get_MotionBlur_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_set_MotionBlur_Public_set_Void_MotionBlur_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_get_Transparency_Public_get_Transparency_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_get_ActiveFilePaths_Public_Static_get_HashSet_1_String_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_get_LastFilePath_Public_get_String_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_get_OnCaptureStart_Public_get_UnityEvent_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_get_BeginFinalFileWritingAction_Public_get_Action_1_FileWritingHandler_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr_set_BeginFinalFileWritingAction_Public_set_Void_Action_1_FileWritingHandler_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeMethodInfoPtr_get_CompletedFileWritingAction_Public_get_Action_1_FileWritingHandler_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_set_CompletedFileWritingAction_Public_set_Void_Action_1_FileWritingHandler_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraRenderResolution_Public_get_Resolution_0;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeMethodInfoPtr_set_CameraRenderResolution_Public_set_Void_Resolution_0;

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraRenderCustomResolution_Public_get_Vector2_0;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeMethodInfoPtr_set_CameraRenderCustomResolution_Public_set_Void_Vector2_0;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraRenderAntiAliasing_Public_get_Int32_0;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeMethodInfoPtr_set_CameraRenderAntiAliasing_Public_set_Void_Int32_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRealTime_Public_get_Boolean_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_set_IsRealTime_Public_set_Void_Boolean_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_get_PersistAcrossSceneLoads_Public_get_Boolean_0;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_set_PersistAcrossSceneLoads_Public_set_Void_Boolean_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioCaptureSource_Public_get_AudioCaptureSource_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioCaptureSource_Public_set_Void_AudioCaptureSource_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_get_ManualAudioSampleRate_Public_get_Int32_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_set_ManualAudioSampleRate_Public_set_Void_Int32_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_get_ManualAudioChannelCount_Public_get_Int32_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr_set_ManualAudioChannelCount_Public_set_Void_Int32_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_get_UnityAudioCapture_Public_get_UnityAudioCapture_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_set_UnityAudioCapture_Public_set_Void_UnityAudioCapture_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_get_ForceAudioInputDeviceIndex_Public_get_Int32_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_set_ForceAudioInputDeviceIndex_Public_set_Void_Int32_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_get_FrameRate_Public_get_Single_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_set_FrameRate_Public_set_Void_Single_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_get_StartTrigger_Public_get_StartTriggerMode_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_set_StartTrigger_Public_set_Void_StartTriggerMode_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_get_StartDelay_Public_get_StartDelayMode_0;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeMethodInfoPtr_set_StartDelay_Public_set_Void_StartDelayMode_0;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeMethodInfoPtr_get_StartDelaySeconds_Public_get_Single_0;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr_set_StartDelaySeconds_Public_set_Void_Single_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr_get_StopMode_Public_get_StopMode_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_set_StopMode_Public_set_Void_StopMode_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_get_StopAfterFramesElapsed_Public_get_Int32_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_set_StopAfterFramesElapsed_Public_set_Void_Int32_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_get_StopAfterSecondsElapsed_Public_get_Single_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_set_StopAfterSecondsElapsed_Public_set_Void_Single_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr_get_PauseCaptureOnAppPause_Public_get_Boolean_0;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeMethodInfoPtr_set_PauseCaptureOnAppPause_Public_set_Void_Boolean_0;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeMethodInfoPtr_get_CaptureStats_Public_get_CaptureStats_0;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr_get_VideoCodecPriorityWindows_Public_get_Il2CppStringArray_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr_set_VideoCodecPriorityWindows_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr_get_VideoCodecPriorityMacOS_Public_get_Il2CppStringArray_0;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr_set_VideoCodecPriorityMacOS_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioCodecPriorityWindows_Public_get_Il2CppStringArray_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioCodecPriorityWindows_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioCodecPriorityMacOS_Public_get_Il2CppStringArray_0;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioCodecPriorityMacOS_Public_set_Void_Il2CppStringArray_0;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeMethodInfoPtr_get_TimelapseScale_Public_get_Int32_0;

		// Token: 0x040003DE RID: 990
		private static readonly IntPtr NativeMethodInfoPtr_set_TimelapseScale_Public_set_Void_Int32_0;

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeMethodInfoPtr_get_FrameUpdate_Public_get_FrameUpdateMode_0;

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeMethodInfoPtr_set_FrameUpdate_Public_set_Void_FrameUpdateMode_0;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeMethodInfoPtr_get_ResolutionDownScale_Public_get_DownScale_0;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeMethodInfoPtr_set_ResolutionDownScale_Public_set_Void_DownScale_0;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeMethodInfoPtr_get_ResolutionDownscaleCustom_Public_get_Vector2_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr_set_ResolutionDownscaleCustom_Public_set_Void_Vector2_0;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeMethodInfoPtr_get_FlipVertically_Public_get_Boolean_0;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeMethodInfoPtr_set_FlipVertically_Public_set_Void_Boolean_0;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeMethodInfoPtr_get_UseWaitForEndOfFrame_Public_get_Boolean_0;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeMethodInfoPtr_set_UseWaitForEndOfFrame_Public_set_Void_Boolean_0;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeMethodInfoPtr_get_LogCaptureStartStop_Public_get_Boolean_0;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr_set_LogCaptureStartStop_Public_set_Void_Boolean_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowOfflineVSyncDisable_Public_get_Boolean_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_set_AllowOfflineVSyncDisable_Public_set_Void_Boolean_0;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeMethodInfoPtr_get_SupportTextureRecreate_Public_get_Boolean_0;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeMethodInfoPtr_set_SupportTextureRecreate_Public_set_Void_Boolean_0;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeMethodInfoPtr_get_TimelineController_Public_get_TimelineController_0;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeMethodInfoPtr_set_TimelineController_Public_set_Void_TimelineController_0;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeMethodInfoPtr_get_VideoPlayerController_Public_get_VideoPlayerController_0;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_set_VideoPlayerController_Public_set_Void_VideoPlayerController_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_get_SelectedVideoCodec_Public_get_Codec_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_get_SelectedAudioCodec_Public_get_Codec_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_get_SelectedAudioInputDevice_Public_get_Device_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr_get_NativeForceVideoCodecIndex_Public_get_Int32_0;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeMethodInfoPtr_set_NativeForceVideoCodecIndex_Public_set_Void_Int32_0;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeMethodInfoPtr_get_NativeForceAudioCodecIndex_Public_get_Int32_0;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeMethodInfoPtr_set_NativeForceAudioCodecIndex_Public_set_Void_Int32_0;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeMethodInfoPtr_get_NativeImageSequenceFormat_Public_get_ImageSequenceFormat_0;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeMethodInfoPtr_set_NativeImageSequenceFormat_Public_set_Void_ImageSequenceFormat_0;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentPlatform_Protected_Static_Platform_0;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr_GetEncoderHints_Public_EncoderHints_Platform_0;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeMethodInfoPtr_SetEncoderHints_Public_Void_EncoderHints_Platform_0;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMediaGallery_Public_Static_Void_String_0;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Protected_Virtual_New_Void_0;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_New_Void_0;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeMethodInfoPtr_SelectCodec_Private_Static_Boolean_byref_Codec_CodecList_Int32_Il2CppStringArray_MediaApi_Boolean_Boolean_0;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeMethodInfoPtr_SelectVideoCodec_Public_Codec_Boolean_0;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeMethodInfoPtr_SelectAudioCodec_Public_Codec_0;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeMethodInfoPtr_SelectAudioInputDevice_Public_Device_0;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr_GetRecordingResolution_Public_Static_Vector2_Int32_Int32_DownScale_Vector2_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_SelectRecordingResolution_Public_Void_Int32_Int32_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_New_Void_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeMethodInfoPtr_FreePendingFileWrites_Private_Void_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationQuit_Private_Void_0;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationFocus_Private_Void_Boolean_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_EncodeTexture_Protected_Void_Texture2D_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr_IsUsingUnityAudioComponent_Protected_Boolean_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_IsUsingMotionBlur_Protected_Boolean_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_EncodePointer_Public_Virtual_New_Void_IntPtr_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_IsPrepared_Public_Boolean_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_IsCapturing_Public_Boolean_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_IsPaused_Public_Boolean_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_GetRecordingWidth_Public_Int32_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_GetRecordingHeight_Public_Int32_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_GenerateTimestampedFilename_Protected_Virtual_New_String_String_String_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_GetFolder_Private_Static_String_OutputPath_String_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_GenerateFilePath_Private_Static_String_OutputPath_String_String_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr_HasExtension_Protected_Static_Boolean_String_String_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_GenerateFilename_Protected_Void_0;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeMethodInfoPtr_FindOrCreateUnityAudioCapture_Public_UnityAudioCapture_Boolean_0;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeMethodInfoPtr_ValidateEditionFeatures_Private_Boolean_0;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCapture_Public_Virtual_New_Boolean_0;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeMethodInfoPtr_QueueStartCapture_Public_Void_0;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_IsStartCaptureQueued_Public_Boolean_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_UpdateInjectionOptions_Protected_Void_StereoPacking_SphericalVideoLayout_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_StartCapture_Public_Boolean_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_PauseCapture_Public_Void_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_ResumeCapture_Public_Void_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_CancelCapture_Public_Void_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_DeleteCapture_Public_Static_Void_OutputTarget_String_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_New_Void_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_get_LastFileSaved_Public_Static_get_String_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_set_LastFileSaved_Public_Static_set_Void_String_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_RenderThreadEvent_Protected_Void_PluginEvent_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_StopCapture_Public_Virtual_New_Void_Boolean_Boolean_Boolean_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_CreatePostOperationsOptions_Private_Static_Options_VideoEncoderHints_String_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_CanApplyPostOperations_Private_Static_Boolean_String_VideoEncoderHints_String_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPostOperations_Protected_Void_String_VideoEncoderHints_String_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_ToggleCapture_Private_Void_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_IsEnoughDiskSpace_Private_Boolean_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_CanContinue_Protected_Boolean_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_RemoveCompletedFileWrites_Private_Void_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_CheckFreeDiskSpace_Private_Void_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_IsStartDelayComplete_Protected_Boolean_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_IsStopTimeReached_Protected_Boolean_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_GetProgress_Public_Single_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_GetSecondsPerCaptureFrame_Protected_Single_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_CanOutputFrame_Protected_Boolean_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_TickFrameTimer_Protected_Void_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_RenormTimer_Protected_Void_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_New_Texture_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_GetSideBySideTexture_Public_Virtual_New_Texture_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_EncodeUnityAudio_Protected_Void_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_EncodeAudio_Public_Void_NativeArray_1_Single_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_EncodeAudio_Public_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeMethodInfoPtr_PreUpdateFrame_Public_Virtual_New_Void_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFrame_Public_Virtual_New_Void_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_InitialiseSideBySideTransparency_Protected_Boolean_Int32_Int32_Boolean_Int32_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_UpdateForSideBySideTransparency_Protected_RenderTexture_Texture_Boolean_Int32_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_ResetFPS_Protected_Void_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFPS_Public_Void_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_GetCameraAntiAliasingLevel_Protected_Int32_Camera_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_GetCaptureFileSize_Public_Int64_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_GetResolution_Public_Static_Void_Resolution_byref_Int32_byref_Int32_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_NextMultipleOf4_Protected_Static_Int32_Int32_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_SetMicrophoneRecordingHint_Public_Void_Boolean_MicrophoneRecordingOptions_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200003A RID: 58
		public enum Resolution
		{
			// Token: 0x0400044F RID: 1103
			POW2_8192x8192,
			// Token: 0x04000450 RID: 1104
			POW2_8192x4096,
			// Token: 0x04000451 RID: 1105
			POW2_4096x4096,
			// Token: 0x04000452 RID: 1106
			POW2_4096x2048,
			// Token: 0x04000453 RID: 1107
			POW2_2048x4096,
			// Token: 0x04000454 RID: 1108
			UHD_3840x2160,
			// Token: 0x04000455 RID: 1109
			UHD_3840x2048,
			// Token: 0x04000456 RID: 1110
			UHD_3840x1920,
			// Token: 0x04000457 RID: 1111
			UHD_2560x1440,
			// Token: 0x04000458 RID: 1112
			POW2_2048x2048,
			// Token: 0x04000459 RID: 1113
			POW2_2048x1024,
			// Token: 0x0400045A RID: 1114
			HD_1920x1080,
			// Token: 0x0400045B RID: 1115
			HD_1280x720,
			// Token: 0x0400045C RID: 1116
			SD_1024x768,
			// Token: 0x0400045D RID: 1117
			SD_800x600,
			// Token: 0x0400045E RID: 1118
			SD_800x450,
			// Token: 0x0400045F RID: 1119
			SD_640x480,
			// Token: 0x04000460 RID: 1120
			SD_640x360,
			// Token: 0x04000461 RID: 1121
			SD_320x240,
			// Token: 0x04000462 RID: 1122
			Original,
			// Token: 0x04000463 RID: 1123
			Custom
		}

		// Token: 0x0200003B RID: 59
		public enum CubemapDepth
		{
			// Token: 0x04000465 RID: 1125
			Depth_24 = 24,
			// Token: 0x04000466 RID: 1126
			Depth_16 = 16,
			// Token: 0x04000467 RID: 1127
			Depth_Zero = 0
		}

		// Token: 0x0200003C RID: 60
		public enum CubemapResolution
		{
			// Token: 0x04000469 RID: 1129
			POW2_8192 = 8192,
			// Token: 0x0400046A RID: 1130
			POW2_4096 = 4096,
			// Token: 0x0400046B RID: 1131
			POW2_2048 = 2048,
			// Token: 0x0400046C RID: 1132
			POW2_1024 = 1024,
			// Token: 0x0400046D RID: 1133
			POW2_512 = 512,
			// Token: 0x0400046E RID: 1134
			POW2_256 = 256
		}

		// Token: 0x0200003D RID: 61
		public enum AntiAliasingLevel
		{
			// Token: 0x04000470 RID: 1136
			UseCurrent,
			// Token: 0x04000471 RID: 1137
			ForceNone,
			// Token: 0x04000472 RID: 1138
			ForceSample2,
			// Token: 0x04000473 RID: 1139
			ForceSample4,
			// Token: 0x04000474 RID: 1140
			ForceSample8
		}

		// Token: 0x0200003E RID: 62
		public enum DownScale
		{
			// Token: 0x04000476 RID: 1142
			Original = 1,
			// Token: 0x04000477 RID: 1143
			Half,
			// Token: 0x04000478 RID: 1144
			Quarter = 4,
			// Token: 0x04000479 RID: 1145
			Eighth = 8,
			// Token: 0x0400047A RID: 1146
			Sixteenth = 16,
			// Token: 0x0400047B RID: 1147
			Custom = 100
		}

		// Token: 0x0200003F RID: 63
		public enum OutputPath
		{
			// Token: 0x0400047D RID: 1149
			RelativeToProject,
			// Token: 0x0400047E RID: 1150
			RelativeToPersistentData,
			// Token: 0x0400047F RID: 1151
			Absolute,
			// Token: 0x04000480 RID: 1152
			RelativeToDesktop,
			// Token: 0x04000481 RID: 1153
			RelativeToPictures,
			// Token: 0x04000482 RID: 1154
			RelativeToVideos,
			// Token: 0x04000483 RID: 1155
			PhotoLibrary,
			// Token: 0x04000484 RID: 1156
			RelativeToTemporaryCachePath,
			// Token: 0x04000485 RID: 1157
			RelativeToPeristentData = 1
		}

		// Token: 0x02000040 RID: 64
		public enum FrameUpdateMode
		{
			// Token: 0x04000487 RID: 1159
			Automatic,
			// Token: 0x04000488 RID: 1160
			Manual
		}

		// Token: 0x02000041 RID: 65
		public enum AudioCaptureDeviceAuthorisationStatus
		{
			// Token: 0x0400048A RID: 1162
			Unavailable = -1,
			// Token: 0x0400048B RID: 1163
			NotDetermined,
			// Token: 0x0400048C RID: 1164
			Denied,
			// Token: 0x0400048D RID: 1165
			Authorised
		}

		// Token: 0x02000042 RID: 66
		public enum PhotoLibraryAccessLevel
		{
			// Token: 0x0400048F RID: 1167
			AddOnly,
			// Token: 0x04000490 RID: 1168
			ReadWrite
		}

		// Token: 0x02000043 RID: 67
		public enum PhotoLibraryAuthorisationStatus
		{
			// Token: 0x04000492 RID: 1170
			Unavailable = -1,
			// Token: 0x04000493 RID: 1171
			NotDetermined,
			// Token: 0x04000494 RID: 1172
			Denied,
			// Token: 0x04000495 RID: 1173
			Authorised
		}
	}
}
