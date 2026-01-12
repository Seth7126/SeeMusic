using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Runtime.InteropServices;
using Il2CppSystem.Threading.Tasks;
using VideoKit.Internal;
using VideoKit.Utilities;

namespace VideoKit.Devices
{
	// Token: 0x0200004E RID: 78
	public sealed class CameraDevice : MediaDevice
	{
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0001293C File Offset: 0x00010B3C
		public unsafe bool frontFacing
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111541, XrefRangeEnd = 1111542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_frontFacing_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x0001298C File Offset: 0x00010B8C
		public unsafe bool flashSupported
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111542, XrefRangeEnd = 1111543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_flashSupported_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x000129DC File Offset: 0x00010BDC
		public unsafe bool torchSupported
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111543, XrefRangeEnd = 1111544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_torchSupported_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00012A2C File Offset: 0x00010C2C
		public unsafe bool exposurePointSupported
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111544, XrefRangeEnd = 1111545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_exposurePointSupported_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00012A7C File Offset: 0x00010C7C
		public unsafe bool focusPointSupported
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111545, XrefRangeEnd = 1111546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_focusPointSupported_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00012ACC File Offset: 0x00010CCC
		public unsafe bool depthStreamingSupported
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111546, XrefRangeEnd = 1111547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_depthStreamingSupported_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00012B1C File Offset: 0x00010D1C
		public unsafe ValueTuple<float, float> fieldOfView
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111547, XrefRangeEnd = 1111552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_fieldOfView_Public_get_ValueTuple_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<float, float>(intPtr);
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00012B68 File Offset: 0x00010D68
		public unsafe ValueTuple<float, float> exposureBiasRange
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111552, XrefRangeEnd = 1111557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_exposureBiasRange_Public_get_ValueTuple_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<float, float>(intPtr);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00012BB4 File Offset: 0x00010DB4
		public unsafe ValueTuple<float, float> exposureDurationRange
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111557, XrefRangeEnd = 1111562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_exposureDurationRange_Public_get_ValueTuple_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<float, float>(intPtr);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00012C00 File Offset: 0x00010E00
		public unsafe ValueTuple<float, float> ISORange
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111562, XrefRangeEnd = 1111567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_ISORange_Public_get_ValueTuple_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<float, float>(intPtr);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00012C4C File Offset: 0x00010E4C
		public unsafe ValueTuple<float, float> zoomRange
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111567, XrefRangeEnd = 1111572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_zoomRange_Public_get_ValueTuple_2_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<float, float>(intPtr);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00012C98 File Offset: 0x00010E98
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00012CE4 File Offset: 0x00010EE4
		public unsafe ValueTuple<int, int> previewResolution
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1111577, RefRangeEnd = 1111580, XrefRangeStart = 1111572, XrefRangeEnd = 1111577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_previewResolution_Public_get_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<int, int>(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111580, XrefRangeEnd = 1111582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_previewResolution_Public_set_Void_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00012D44 File Offset: 0x00010F44
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00012D90 File Offset: 0x00010F90
		public unsafe ValueTuple<int, int> photoResolution
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111582, XrefRangeEnd = 1111587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_photoResolution_Public_get_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<int, int>(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111587, XrefRangeEnd = 1111589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_photoResolution_Public_set_Void_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00012DF0 File Offset: 0x00010FF0
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00012E40 File Offset: 0x00011040
		public unsafe int frameRate
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1111591, RefRangeEnd = 1111592, XrefRangeStart = 1111589, XrefRangeEnd = 1111591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_frameRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111592, XrefRangeEnd = 1111594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_frameRate_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00012E94 File Offset: 0x00011094
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00012EE4 File Offset: 0x000110E4
		public unsafe CameraDevice.ExposureMode exposureMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111594, XrefRangeEnd = 1111596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_exposureMode_Public_get_ExposureMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111596, XrefRangeEnd = 1111598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_exposureMode_Public_set_Void_ExposureMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00012F38 File Offset: 0x00011138
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00012F88 File Offset: 0x00011188
		public unsafe float exposureBias
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111598, XrefRangeEnd = 1111600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_exposureBias_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111600, XrefRangeEnd = 1111602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_exposureBias_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00012FDC File Offset: 0x000111DC
		public unsafe float exposureDuration
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111602, XrefRangeEnd = 1111604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_exposureDuration_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0001302C File Offset: 0x0001122C
		public unsafe float prop_Single_0
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111604, XrefRangeEnd = 1111606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_ISO_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060003BB RID: 955 RVA: 0x0001307C File Offset: 0x0001127C
		// (set) Token: 0x060003BC RID: 956 RVA: 0x000130CC File Offset: 0x000112CC
		public unsafe CameraDevice.FlashMode flashMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111606, XrefRangeEnd = 1111608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_flashMode_Public_get_FlashMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111608, XrefRangeEnd = 1111610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_flashMode_Public_set_Void_FlashMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00013120 File Offset: 0x00011320
		// (set) Token: 0x060003BE RID: 958 RVA: 0x00013170 File Offset: 0x00011370
		public unsafe CameraDevice.FocusMode focusMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111610, XrefRangeEnd = 1111612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_focusMode_Public_get_FocusMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111612, XrefRangeEnd = 1111614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_focusMode_Public_set_Void_FocusMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060003BF RID: 959 RVA: 0x000131C4 File Offset: 0x000113C4
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00013214 File Offset: 0x00011414
		public unsafe CameraDevice.TorchMode torchMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111614, XrefRangeEnd = 1111616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_torchMode_Public_get_TorchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111616, XrefRangeEnd = 1111618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_torchMode_Public_set_Void_TorchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00013268 File Offset: 0x00011468
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x000132B8 File Offset: 0x000114B8
		public unsafe CameraDevice.WhiteBalanceMode whiteBalanceMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111618, XrefRangeEnd = 1111620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_whiteBalanceMode_Public_get_WhiteBalanceMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111620, XrefRangeEnd = 1111622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_whiteBalanceMode_Public_set_Void_WhiteBalanceMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x0001330C File Offset: 0x0001150C
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x0001335C File Offset: 0x0001155C
		public unsafe CameraDevice.VideoStabilizationMode videoStabilizationMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111622, XrefRangeEnd = 1111624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_videoStabilizationMode_Public_get_VideoStabilizationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111624, XrefRangeEnd = 1111626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_videoStabilizationMode_Public_set_Void_VideoStabilizationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x000133B0 File Offset: 0x000115B0
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00013400 File Offset: 0x00011600
		public unsafe float zoomRatio
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111626, XrefRangeEnd = 1111628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_zoomRatio_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111628, XrefRangeEnd = 1111630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_set_zoomRatio_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00013454 File Offset: 0x00011654
		[CallerCount(0)]
		public unsafe bool ExposureModeSupported(CameraDevice.ExposureMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_ExposureModeSupported_Public_Boolean_ExposureMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x000134B8 File Offset: 0x000116B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111630, XrefRangeEnd = 1111631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FocusModeSupported(CameraDevice.FocusMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_FocusModeSupported_Public_Boolean_FocusMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0001351C File Offset: 0x0001171C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111631, XrefRangeEnd = 1111632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WhiteBalanceModeSupported(CameraDevice.WhiteBalanceMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_WhiteBalanceModeSupported_Public_Boolean_WhiteBalanceMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00013580 File Offset: 0x00011780
		[CallerCount(0)]
		public unsafe bool VideoStabilizationModeSupported(CameraDevice.VideoStabilizationMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_VideoStabilizationModeSupported_Public_Boolean_VideoStabilizationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000135E4 File Offset: 0x000117E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111632, XrefRangeEnd = 1111634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetExposureDuration(float duration, float param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref duration;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_SetExposureDuration_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0001364C File Offset: 0x0001184C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111634, XrefRangeEnd = 1111636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetExposurePoint(float x, float y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_SetExposurePoint_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000136B4 File Offset: 0x000118B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111636, XrefRangeEnd = 1111638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFocusPoint(float x, float y)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_SetFocusPoint_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0001371C File Offset: 0x0001191C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1111666, RefRangeEnd = 1111668, XrefRangeStart = 1111638, XrefRangeEnd = 1111666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartRunning(Action<CameraImage> handler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_StartRunning_Public_Void_Action_1_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00013778 File Offset: 0x00011978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111668, XrefRangeEnd = 1111674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartRunning(Action<CameraImage, CameraImage> handler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_StartRunning_Internal_Void_Action_2_CameraImage_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000137D4 File Offset: 0x000119D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111674, XrefRangeEnd = 1111680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StopRunning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00013818 File Offset: 0x00011A18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111680, XrefRangeEnd = 1111702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CapturePhoto(Action<CameraImage> handler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_CapturePhoto_Public_Void_Action_1_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00013874 File Offset: 0x00011A74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1111703, RefRangeEnd = 1111704, XrefRangeStart = 1111702, XrefRangeEnd = 1111703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MediaDevice.PermissionStatus> CheckPermissions(bool request = true)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref request;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_CheckPermissions_Public_Static_Task_1_PermissionStatus_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MediaDevice.PermissionStatus>>(intPtr3) : null;
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x000138D0 File Offset: 0x00011AD0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1111717, RefRangeEnd = 1111720, XrefRangeStart = 1111704, XrefRangeEnd = 1111717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Il2CppReferenceArray<CameraDevice>> Discover()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_Discover_Public_Static_Task_1_Il2CppReferenceArray_1_CameraDevice_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<CameraDevice>>>(intPtr3) : null;
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00013918 File Offset: 0x00011B18
		public unsafe int priority
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_get_priority_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00013968 File Offset: 0x00011B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111720, XrefRangeEnd = 1111723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000139B4 File Offset: 0x00011BB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1111744, RefRangeEnd = 1111745, XrefRangeStart = 1111723, XrefRangeEnd = 1111744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Il2CppReferenceArray<CameraDevice>> DiscoverNative()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_DiscoverNative_Private_Static_Task_1_Il2CppReferenceArray_1_CameraDevice_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<CameraDevice>>>(intPtr3) : null;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x000139FC File Offset: 0x00011BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111745, XrefRangeEnd = 1111789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnDiscoverCameras(IntPtr context, IntPtr devices, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref devices;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_OnDiscoverCameras_Private_Static_Void_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00013A68 File Offset: 0x00011C68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111789, XrefRangeEnd = 1111798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnPreviewImage(IntPtr context, IntPtr sampleBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_OnPreviewImage_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00013AC0 File Offset: 0x00011CC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111798, XrefRangeEnd = 1111808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnPhotoImage(IntPtr context, IntPtr sampleBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.NativeMethodInfoPtr_OnPhotoImage_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00013B18 File Offset: 0x00011D18
		// Note: this type is marked as 'beforefieldinit'.
		static CameraDevice()
		{
			Il2CppClassPointerStore<CameraDevice>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices", "CameraDevice");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr);
			CameraDevice.NativeFieldInfoPtr_previewHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, "previewHandle");
			CameraDevice.NativeFieldInfoPtr_lifecycleHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, "lifecycleHelper");
			CameraDevice.NativeMethodInfoPtr_get_frontFacing_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663655);
			CameraDevice.NativeMethodInfoPtr_get_flashSupported_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663656);
			CameraDevice.NativeMethodInfoPtr_get_torchSupported_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663657);
			CameraDevice.NativeMethodInfoPtr_get_exposurePointSupported_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663658);
			CameraDevice.NativeMethodInfoPtr_get_focusPointSupported_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663659);
			CameraDevice.NativeMethodInfoPtr_get_depthStreamingSupported_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663660);
			CameraDevice.NativeMethodInfoPtr_get_fieldOfView_Public_get_ValueTuple_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663661);
			CameraDevice.NativeMethodInfoPtr_get_exposureBiasRange_Public_get_ValueTuple_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663662);
			CameraDevice.NativeMethodInfoPtr_get_exposureDurationRange_Public_get_ValueTuple_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663663);
			CameraDevice.NativeMethodInfoPtr_get_ISORange_Public_get_ValueTuple_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663664);
			CameraDevice.NativeMethodInfoPtr_get_zoomRange_Public_get_ValueTuple_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663665);
			CameraDevice.NativeMethodInfoPtr_get_previewResolution_Public_get_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663666);
			CameraDevice.NativeMethodInfoPtr_set_previewResolution_Public_set_Void_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663667);
			CameraDevice.NativeMethodInfoPtr_get_photoResolution_Public_get_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663668);
			CameraDevice.NativeMethodInfoPtr_set_photoResolution_Public_set_Void_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663669);
			CameraDevice.NativeMethodInfoPtr_get_frameRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663670);
			CameraDevice.NativeMethodInfoPtr_set_frameRate_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663671);
			CameraDevice.NativeMethodInfoPtr_get_exposureMode_Public_get_ExposureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663672);
			CameraDevice.NativeMethodInfoPtr_set_exposureMode_Public_set_Void_ExposureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663673);
			CameraDevice.NativeMethodInfoPtr_get_exposureBias_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663674);
			CameraDevice.NativeMethodInfoPtr_set_exposureBias_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663675);
			CameraDevice.NativeMethodInfoPtr_get_exposureDuration_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663676);
			CameraDevice.NativeMethodInfoPtr_get_ISO_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663677);
			CameraDevice.NativeMethodInfoPtr_get_flashMode_Public_get_FlashMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663678);
			CameraDevice.NativeMethodInfoPtr_set_flashMode_Public_set_Void_FlashMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663679);
			CameraDevice.NativeMethodInfoPtr_get_focusMode_Public_get_FocusMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663680);
			CameraDevice.NativeMethodInfoPtr_set_focusMode_Public_set_Void_FocusMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663681);
			CameraDevice.NativeMethodInfoPtr_get_torchMode_Public_get_TorchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663682);
			CameraDevice.NativeMethodInfoPtr_set_torchMode_Public_set_Void_TorchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663683);
			CameraDevice.NativeMethodInfoPtr_get_whiteBalanceMode_Public_get_WhiteBalanceMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663684);
			CameraDevice.NativeMethodInfoPtr_set_whiteBalanceMode_Public_set_Void_WhiteBalanceMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663685);
			CameraDevice.NativeMethodInfoPtr_get_videoStabilizationMode_Public_get_VideoStabilizationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663686);
			CameraDevice.NativeMethodInfoPtr_set_videoStabilizationMode_Public_set_Void_VideoStabilizationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663687);
			CameraDevice.NativeMethodInfoPtr_get_zoomRatio_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663688);
			CameraDevice.NativeMethodInfoPtr_set_zoomRatio_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663689);
			CameraDevice.NativeMethodInfoPtr_ExposureModeSupported_Public_Boolean_ExposureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663690);
			CameraDevice.NativeMethodInfoPtr_FocusModeSupported_Public_Boolean_FocusMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663691);
			CameraDevice.NativeMethodInfoPtr_WhiteBalanceModeSupported_Public_Boolean_WhiteBalanceMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663692);
			CameraDevice.NativeMethodInfoPtr_VideoStabilizationModeSupported_Public_Boolean_VideoStabilizationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663693);
			CameraDevice.NativeMethodInfoPtr_SetExposureDuration_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663694);
			CameraDevice.NativeMethodInfoPtr_SetExposurePoint_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663695);
			CameraDevice.NativeMethodInfoPtr_SetFocusPoint_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663696);
			CameraDevice.NativeMethodInfoPtr_StartRunning_Public_Void_Action_1_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663697);
			CameraDevice.NativeMethodInfoPtr_StartRunning_Internal_Void_Action_2_CameraImage_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663698);
			CameraDevice.NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663699);
			CameraDevice.NativeMethodInfoPtr_CapturePhoto_Public_Void_Action_1_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663700);
			CameraDevice.NativeMethodInfoPtr_CheckPermissions_Public_Static_Task_1_PermissionStatus_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663701);
			CameraDevice.NativeMethodInfoPtr_Discover_Public_Static_Task_1_Il2CppReferenceArray_1_CameraDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663702);
			CameraDevice.NativeMethodInfoPtr_get_priority_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663703);
			CameraDevice.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663705);
			CameraDevice.NativeMethodInfoPtr_DiscoverNative_Private_Static_Task_1_Il2CppReferenceArray_1_CameraDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663706);
			CameraDevice.NativeMethodInfoPtr_OnDiscoverCameras_Private_Static_Void_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663707);
			CameraDevice.NativeMethodInfoPtr_OnPreviewImage_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663708);
			CameraDevice.NativeMethodInfoPtr_OnPhotoImage_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, 100663709);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0001207C File Offset: 0x0001027C
		public CameraDevice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00013FA8 File Offset: 0x000121A8
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00013FD0 File Offset: 0x000121D0
		public unsafe GCHandle previewHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.NativeFieldInfoPtr_previewHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.NativeFieldInfoPtr_previewHandle)) = value;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00013FF4 File Offset: 0x000121F4
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00014028 File Offset: 0x00012228
		public unsafe LifecycleHelper lifecycleHelper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.NativeFieldInfoPtr_lifecycleHelper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LifecycleHelper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.NativeFieldInfoPtr_lifecycleHelper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeFieldInfoPtr_previewHandle;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeFieldInfoPtr_lifecycleHelper;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeMethodInfoPtr_get_frontFacing_Public_get_Boolean_0;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeMethodInfoPtr_get_flashSupported_Public_get_Boolean_0;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_get_torchSupported_Public_get_Boolean_0;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeMethodInfoPtr_get_exposurePointSupported_Public_get_Boolean_0;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeMethodInfoPtr_get_focusPointSupported_Public_get_Boolean_0;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeMethodInfoPtr_get_depthStreamingSupported_Internal_get_Boolean_0;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_get_fieldOfView_Public_get_ValueTuple_2_Single_Single_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeMethodInfoPtr_get_exposureBiasRange_Public_get_ValueTuple_2_Single_Single_0;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr_get_exposureDurationRange_Public_get_ValueTuple_2_Single_Single_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_get_ISORange_Public_get_ValueTuple_2_Single_Single_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_get_zoomRange_Public_get_ValueTuple_2_Single_Single_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_get_previewResolution_Public_get_ValueTuple_2_Int32_Int32_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_set_previewResolution_Public_set_Void_ValueTuple_2_Int32_Int32_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr_get_photoResolution_Public_get_ValueTuple_2_Int32_Int32_0;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_set_photoResolution_Public_set_Void_ValueTuple_2_Int32_Int32_0;

		// Token: 0x040002DA RID: 730
		private static readonly IntPtr NativeMethodInfoPtr_get_frameRate_Public_get_Int32_0;

		// Token: 0x040002DB RID: 731
		private static readonly IntPtr NativeMethodInfoPtr_set_frameRate_Public_set_Void_Int32_0;

		// Token: 0x040002DC RID: 732
		private static readonly IntPtr NativeMethodInfoPtr_get_exposureMode_Public_get_ExposureMode_0;

		// Token: 0x040002DD RID: 733
		private static readonly IntPtr NativeMethodInfoPtr_set_exposureMode_Public_set_Void_ExposureMode_0;

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeMethodInfoPtr_get_exposureBias_Public_get_Single_0;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeMethodInfoPtr_set_exposureBias_Public_set_Void_Single_0;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeMethodInfoPtr_get_exposureDuration_Public_get_Single_0;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeMethodInfoPtr_get_ISO_Public_get_Single_0;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeMethodInfoPtr_get_flashMode_Public_get_FlashMode_0;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr_set_flashMode_Public_set_Void_FlashMode_0;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeMethodInfoPtr_get_focusMode_Public_get_FocusMode_0;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeMethodInfoPtr_set_focusMode_Public_set_Void_FocusMode_0;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeMethodInfoPtr_get_torchMode_Public_get_TorchMode_0;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeMethodInfoPtr_set_torchMode_Public_set_Void_TorchMode_0;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeMethodInfoPtr_get_whiteBalanceMode_Public_get_WhiteBalanceMode_0;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeMethodInfoPtr_set_whiteBalanceMode_Public_set_Void_WhiteBalanceMode_0;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeMethodInfoPtr_get_videoStabilizationMode_Public_get_VideoStabilizationMode_0;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeMethodInfoPtr_set_videoStabilizationMode_Public_set_Void_VideoStabilizationMode_0;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeMethodInfoPtr_get_zoomRatio_Public_get_Single_0;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeMethodInfoPtr_set_zoomRatio_Public_set_Void_Single_0;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeMethodInfoPtr_ExposureModeSupported_Public_Boolean_ExposureMode_0;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeMethodInfoPtr_FocusModeSupported_Public_Boolean_FocusMode_0;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr_WhiteBalanceModeSupported_Public_Boolean_WhiteBalanceMode_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_VideoStabilizationModeSupported_Public_Boolean_VideoStabilizationMode_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_SetExposureDuration_Public_Void_Single_Single_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_SetExposurePoint_Public_Void_Single_Single_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_SetFocusPoint_Public_Void_Single_Single_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_StartRunning_Public_Void_Action_1_CameraImage_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_StartRunning_Internal_Void_Action_2_CameraImage_CameraImage_0;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr_CapturePhoto_Public_Void_Action_1_CameraImage_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_CheckPermissions_Public_Static_Task_1_PermissionStatus_Boolean_0;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeMethodInfoPtr_Discover_Public_Static_Task_1_Il2CppReferenceArray_1_CameraDevice_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeMethodInfoPtr_get_priority_Private_get_Int32_0;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_DiscoverNative_Private_Static_Task_1_Il2CppReferenceArray_1_CameraDevice_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_OnDiscoverCameras_Private_Static_Void_IntPtr_IntPtr_Int32_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_OnPreviewImage_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_OnPhotoImage_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x0200004F RID: 79
		public enum ExposureMode
		{
			// Token: 0x04000302 RID: 770
			Continuous,
			// Token: 0x04000303 RID: 771
			Locked,
			// Token: 0x04000304 RID: 772
			Manual
		}

		// Token: 0x02000050 RID: 80
		public enum FlashMode
		{
			// Token: 0x04000306 RID: 774
			Off,
			// Token: 0x04000307 RID: 775
			On,
			// Token: 0x04000308 RID: 776
			Auto
		}

		// Token: 0x02000051 RID: 81
		public enum FocusMode
		{
			// Token: 0x0400030A RID: 778
			Continuous,
			// Token: 0x0400030B RID: 779
			Locked
		}

		// Token: 0x02000052 RID: 82
		public enum TorchMode
		{
			// Token: 0x0400030D RID: 781
			Off,
			// Token: 0x0400030E RID: 782
			Maximum = 100
		}

		// Token: 0x02000053 RID: 83
		public enum VideoStabilizationMode
		{
			// Token: 0x04000310 RID: 784
			Off,
			// Token: 0x04000311 RID: 785
			Standard
		}

		// Token: 0x02000054 RID: 84
		public enum WhiteBalanceMode
		{
			// Token: 0x04000313 RID: 787
			Continuous,
			// Token: 0x04000314 RID: 788
			Locked
		}

		// Token: 0x02000055 RID: 85
		[ObfuscatedName("VideoKit.Devices.CameraDevice/<>c__DisplayClass72_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0 : Object
		{
			// Token: 0x060003E0 RID: 992 RVA: 0x00014050 File Offset: 0x00012250
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003E1 RID: 993 RVA: 0x0001409C File Offset: 0x0001229C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111497, XrefRangeEnd = 1111498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _StartRunning_b__0(IntPtr sampleBuffer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref sampleBuffer;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0.NativeMethodInfoPtr__StartRunning_b__0_Internal_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003E2 RID: 994 RVA: 0x000140F0 File Offset: 0x000122F0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0()
			{
				Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, "<>c__DisplayClass72_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0>.NativeClassPtr);
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0.NativeFieldInfoPtr_handler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0>.NativeClassPtr, "handler");
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0.NativeFieldInfoPtr_field_Public_CameraDevice_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0>.NativeClassPtr, "<>4__this");
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0>.NativeClassPtr, 100663710);
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0.NativeMethodInfoPtr__StartRunning_b__0_Internal_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0>.NativeClassPtr, 100663711);
			}

			// Token: 0x060003E3 RID: 995 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x060003E4 RID: 996 RVA: 0x0001416C File Offset: 0x0001236C
			// (set) Token: 0x060003E5 RID: 997 RVA: 0x000141A0 File Offset: 0x000123A0
			public unsafe Action<CameraImage> handler
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0.NativeFieldInfoPtr_handler);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<CameraImage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0.NativeFieldInfoPtr_handler), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x060003E6 RID: 998 RVA: 0x000141C8 File Offset: 0x000123C8
			// (set) Token: 0x060003E7 RID: 999 RVA: 0x000141FC File Offset: 0x000123FC
			public unsafe CameraDevice field_Public_CameraDevice_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0.NativeFieldInfoPtr_field_Public_CameraDevice_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraDevice>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn0.NativeFieldInfoPtr_field_Public_CameraDevice_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000315 RID: 789
			private static readonly IntPtr NativeFieldInfoPtr_handler;

			// Token: 0x04000316 RID: 790
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CameraDevice_0;

			// Token: 0x04000317 RID: 791
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000318 RID: 792
			private static readonly IntPtr NativeMethodInfoPtr__StartRunning_b__0_Internal_Void_IntPtr_0;
		}

		// Token: 0x02000056 RID: 86
		[ObfuscatedName("VideoKit.Devices.CameraDevice/<>c__DisplayClass75_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1 : Object
		{
			// Token: 0x060003E8 RID: 1000 RVA: 0x00014224 File Offset: 0x00012424
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003E9 RID: 1001 RVA: 0x00014270 File Offset: 0x00012470
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _CapturePhoto_b__0(IntPtr sampleBuffer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref sampleBuffer;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1.NativeMethodInfoPtr__CapturePhoto_b__0_Internal_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003EA RID: 1002 RVA: 0x000142C4 File Offset: 0x000124C4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1()
			{
				Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, "<>c__DisplayClass75_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1>.NativeClassPtr);
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1.NativeFieldInfoPtr_handler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1>.NativeClassPtr, "handler");
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1.NativeFieldInfoPtr_field_Public_CameraDevice_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1>.NativeClassPtr, "<>4__this");
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1>.NativeClassPtr, 100663712);
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1.NativeMethodInfoPtr__CapturePhoto_b__0_Internal_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1>.NativeClassPtr, 100663713);
			}

			// Token: 0x060003EB RID: 1003 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x060003EC RID: 1004 RVA: 0x00014340 File Offset: 0x00012540
			// (set) Token: 0x060003ED RID: 1005 RVA: 0x00014374 File Offset: 0x00012574
			public unsafe Action<CameraImage> handler
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1.NativeFieldInfoPtr_handler);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<CameraImage>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1.NativeFieldInfoPtr_handler), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x060003EE RID: 1006 RVA: 0x0001439C File Offset: 0x0001259C
			// (set) Token: 0x060003EF RID: 1007 RVA: 0x000143D0 File Offset: 0x000125D0
			public unsafe CameraDevice field_Public_CameraDevice_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1.NativeFieldInfoPtr_field_Public_CameraDevice_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraDevice>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.ObjectCompilerGeneratedNPrivateSealedAc1CahaVoCasaVoIn1.NativeFieldInfoPtr_field_Public_CameraDevice_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000319 RID: 793
			private static readonly IntPtr NativeFieldInfoPtr_handler;

			// Token: 0x0400031A RID: 794
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CameraDevice_0;

			// Token: 0x0400031B RID: 795
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400031C RID: 796
			private static readonly IntPtr NativeMethodInfoPtr__CapturePhoto_b__0_Internal_Void_IntPtr_0;
		}

		// Token: 0x02000057 RID: 87
		[ObfuscatedName("VideoKit.Devices.CameraDevice/<Discover>d__77")]
		public sealed class _Discover_d__77 : ValueType
		{
			// Token: 0x060003F0 RID: 1008 RVA: 0x000143F8 File Offset: 0x000125F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111498, XrefRangeEnd = 1111530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice._Discover_d__77.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003F1 RID: 1009 RVA: 0x00014440 File Offset: 0x00012640
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111530, XrefRangeEnd = 1111536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice._Discover_d__77.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060003F2 RID: 1010 RVA: 0x000144A0 File Offset: 0x000126A0
			// Note: this type is marked as 'beforefieldinit'.
			static _Discover_d__77()
			{
				Il2CppClassPointerStore<CameraDevice._Discover_d__77>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, "<Discover>d__77");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraDevice._Discover_d__77>.NativeClassPtr);
				CameraDevice._Discover_d__77.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice._Discover_d__77>.NativeClassPtr, "<>1__state");
				CameraDevice._Discover_d__77.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice._Discover_d__77>.NativeClassPtr, "<>t__builder");
				CameraDevice._Discover_d__77.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice._Discover_d__77>.NativeClassPtr, "<>u__1");
				CameraDevice._Discover_d__77.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice._Discover_d__77>.NativeClassPtr, "<>u__2");
				CameraDevice._Discover_d__77.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice._Discover_d__77>.NativeClassPtr, 100663714);
				CameraDevice._Discover_d__77.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice._Discover_d__77>.NativeClassPtr, 100663715);
			}

			// Token: 0x060003F3 RID: 1011 RVA: 0x000033EF File Offset: 0x000015EF
			public _Discover_d__77(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060003F4 RID: 1012 RVA: 0x00014543 File Offset: 0x00012743
			public _Discover_d__77()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraDevice._Discover_d__77>.NativeClassPtr))
			{
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00014558 File Offset: 0x00012758
			// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00014580 File Offset: 0x00012780
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice._Discover_d__77.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice._Discover_d__77.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x060003F7 RID: 1015 RVA: 0x000145A4 File Offset: 0x000127A4
			// (set) Token: 0x060003F8 RID: 1016 RVA: 0x000145D8 File Offset: 0x000127D8
			public unsafe AsyncTaskMethodBuilder<Il2CppReferenceArray<CameraDevice>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice._Discover_d__77.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Il2CppReferenceArray<CameraDevice>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice._Discover_d__77.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00014600 File Offset: 0x00012800
			// (set) Token: 0x060003FA RID: 1018 RVA: 0x00014634 File Offset: 0x00012834
			public unsafe TaskAwaiter<VideoKit.Status> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice._Discover_d__77.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<VideoKit.Status>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice._Discover_d__77.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x060003FB RID: 1019 RVA: 0x0001465C File Offset: 0x0001285C
			// (set) Token: 0x060003FC RID: 1020 RVA: 0x00014690 File Offset: 0x00012890
			public unsafe TaskAwaiter<Il2CppReferenceArray<CameraDevice>> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice._Discover_d__77.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<CameraDevice>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice._Discover_d__77.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400031D RID: 797
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400031E RID: 798
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400031F RID: 799
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000320 RID: 800
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000321 RID: 801
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000322 RID: 802
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000058 RID: 88
		[ObfuscatedName("VideoKit.Devices.CameraDevice/<>c__DisplayClass85_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIndeUnique : Object
		{
			// Token: 0x060003FD RID: 1021 RVA: 0x000146B8 File Offset: 0x000128B8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIndeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003FE RID: 1022 RVA: 0x00014704 File Offset: 0x00012904
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111536, XrefRangeEnd = 1111541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CameraDevice _OnDiscoverCameras_b__0(int idx)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref idx;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeMethodInfoPtr__OnDiscoverCameras_b__0_Internal_CameraDevice_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<CameraDevice>(intPtr3) : null;
				}
			}

			// Token: 0x060003FF RID: 1023 RVA: 0x0001476C File Offset: 0x0001296C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIndeUnique()
			{
				Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, "<>c__DisplayClass85_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr);
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeFieldInfoPtr_devices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr, "devices");
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr, 100663716);
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeMethodInfoPtr__OnDiscoverCameras_b__0_Internal_CameraDevice_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr, 100663717);
			}

			// Token: 0x06000400 RID: 1024 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedIndeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x06000401 RID: 1025 RVA: 0x000147D4 File Offset: 0x000129D4
			// (set) Token: 0x06000402 RID: 1026 RVA: 0x000147FC File Offset: 0x000129FC
			public unsafe IntPtr devices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeFieldInfoPtr_devices);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeFieldInfoPtr_devices)) = value;
				}
			}

			// Token: 0x04000323 RID: 803
			private static readonly IntPtr NativeFieldInfoPtr_devices;

			// Token: 0x04000324 RID: 804
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000325 RID: 805
			private static readonly IntPtr NativeMethodInfoPtr__OnDiscoverCameras_b__0_Internal_CameraDevice_Int32_0;
		}

		// Token: 0x02000059 RID: 89
		[ObfuscatedName("VideoKit.Devices.CameraDevice/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique : Object
		{
			// Token: 0x06000403 RID: 1027 RVA: 0x00014820 File Offset: 0x00012A20
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000404 RID: 1028 RVA: 0x0001486C File Offset: 0x00012A6C
			[CallerCount(0)]
			public unsafe int _OnDiscoverCameras_b__85_1(CameraDevice camera)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique.NativeMethodInfoPtr__OnDiscoverCameras_b__85_1_Internal_Int32_CameraDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000405 RID: 1029 RVA: 0x000148D4 File Offset: 0x00012AD4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique()
			{
				Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraDevice>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique>.NativeClassPtr);
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique>.NativeClassPtr, "<>9");
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique.NativeFieldInfoPtr___9__85_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique>.NativeClassPtr, "<>9__85_1");
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique>.NativeClassPtr, 100663719);
				CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique.NativeMethodInfoPtr__OnDiscoverCameras_b__85_1_Internal_Int32_CameraDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique>.NativeClassPtr, 100663720);
			}

			// Token: 0x06000406 RID: 1030 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x06000407 RID: 1031 RVA: 0x00014950 File Offset: 0x00012B50
			// (set) Token: 0x06000408 RID: 1032 RVA: 0x0001497B File Offset: 0x00012B7B
			public unsafe static CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x06000409 RID: 1033 RVA: 0x00014990 File Offset: 0x00012B90
			// (set) Token: 0x0600040A RID: 1034 RVA: 0x000149BB File Offset: 0x00012BBB
			public unsafe static Func<CameraDevice, int> __9__85_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique.NativeFieldInfoPtr___9__85_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<CameraDevice, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CameraDevice.ObjectCompilerGeneratedNPrivateSealedObFu2CaInUnique.NativeFieldInfoPtr___9__85_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000326 RID: 806
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000327 RID: 807
			private static readonly IntPtr NativeFieldInfoPtr___9__85_1;

			// Token: 0x04000328 RID: 808
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000329 RID: 809
			private static readonly IntPtr NativeMethodInfoPtr__OnDiscoverCameras_b__85_1_Internal_Int32_CameraDevice_0;
		}
	}
}
