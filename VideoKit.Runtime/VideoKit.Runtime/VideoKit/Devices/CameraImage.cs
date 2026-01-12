using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace VideoKit.Devices
{
	// Token: 0x0200005A RID: 90
	public sealed class CameraImage : ValueType
	{
		// Token: 0x0600040B RID: 1035 RVA: 0x000149D0 File Offset: 0x00012BD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1111811, RefRangeEnd = 1111813, XrefRangeStart = 1111808, XrefRangeEnd = 1111811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraImage Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraImage.NativeMethodInfoPtr_Clone_Public_CameraImage_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new CameraImage(intPtr);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00014A20 File Offset: 0x00012C20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1111898, RefRangeEnd = 1111900, XrefRangeStart = 1111813, XrefRangeEnd = 1111898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraImage(CameraDevice device, IntPtr image)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraImage>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref image;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraImage.NativeMethodInfoPtr__ctor_Internal_Void_CameraDevice_IntPtr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00014A9C File Offset: 0x00012C9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111900, XrefRangeEnd = 1111903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraImage(CameraDevice device, NativeArray<byte> pixelBuffer, CameraImage.Format format, int width, int height, int rowStride, long timestamp, bool mirrored, Il2CppReferenceArray<CameraImage.Plane> planes = null, Il2CppStructArray<float> intrinsics = null, Nullable<float> exposureBias = null, Nullable<float> exposureDuration = null, Nullable<float> param_13 = null, Nullable<float> focalLength = null, Nullable<float> fNumber = null, Nullable<float> brightness = null, IntPtr nativeImage = default(IntPtr))
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraImage>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)17) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pixelBuffer));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rowStride;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mirrored;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(planes);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(intrinsics);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exposureBias);
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exposureDuration);
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_13);
			ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(focalLength);
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fNumber);
			ptr[checked(unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(brightness);
			ptr[checked(unchecked((UIntPtr)16) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativeImage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraImage.NativeMethodInfoPtr__ctor_Private_Void_CameraDevice_NativeArray_1_Byte_Format_Int32_Int32_Int32_Int64_Boolean_Il2CppReferenceArray_1_Plane_Il2CppStructArray_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_IntPtr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00014C70 File Offset: 0x00012E70
		// Note: this type is marked as 'beforefieldinit'.
		static CameraImage()
		{
			Il2CppClassPointerStore<CameraImage>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices", "CameraImage");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraImage>.NativeClassPtr);
			CameraImage.NativeFieldInfoPtr_device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "device");
			CameraImage.NativeFieldInfoPtr_pixelBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "pixelBuffer");
			CameraImage.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "format");
			CameraImage.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "width");
			CameraImage.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "height");
			CameraImage.NativeFieldInfoPtr_rowStride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "rowStride");
			CameraImage.NativeFieldInfoPtr_timestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "timestamp");
			CameraImage.NativeFieldInfoPtr_verticallyMirrored = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "verticallyMirrored");
			CameraImage.NativeFieldInfoPtr_planes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "planes");
			CameraImage.NativeFieldInfoPtr_intrinsics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "intrinsics");
			CameraImage.NativeFieldInfoPtr_exposureBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "exposureBias");
			CameraImage.NativeFieldInfoPtr_exposureDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "exposureDuration");
			CameraImage.NativeFieldInfoPtr_field_Public_Nullable_1_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "ISO");
			CameraImage.NativeFieldInfoPtr_focalLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "focalLength");
			CameraImage.NativeFieldInfoPtr_fNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "fNumber");
			CameraImage.NativeFieldInfoPtr_brightness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "brightness");
			CameraImage.NativeFieldInfoPtr_nativeImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "nativeImage");
			CameraImage.NativeMethodInfoPtr_Clone_Public_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, 100663721);
			CameraImage.NativeMethodInfoPtr__ctor_Internal_Void_CameraDevice_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, 100663722);
			CameraImage.NativeMethodInfoPtr__ctor_Private_Void_CameraDevice_NativeArray_1_Byte_Format_Int32_Int32_Int32_Int64_Boolean_Il2CppReferenceArray_1_Plane_Il2CppStructArray_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, 100663723);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000033EF File Offset: 0x000015EF
		public CameraImage(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00014E30 File Offset: 0x00013030
		public CameraImage()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraImage>.NativeClassPtr))
		{
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00014E44 File Offset: 0x00013044
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x00014E78 File Offset: 0x00013078
		public unsafe CameraDevice device
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_device);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraDevice>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_device), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00014EA0 File Offset: 0x000130A0
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00014ED2 File Offset: 0x000130D2
		public NativeArray<byte> pixelBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_pixelBuffer);
				return new NativeArray<byte>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<byte>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_pixelBuffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<byte>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00014F08 File Offset: 0x00013108
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00014F30 File Offset: 0x00013130
		public unsafe CameraImage.Format format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_format)) = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00014F54 File Offset: 0x00013154
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x00014F7C File Offset: 0x0001317C
		public unsafe int width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_width)) = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00014FA0 File Offset: 0x000131A0
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00014FC8 File Offset: 0x000131C8
		public unsafe int height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_height)) = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00014FEC File Offset: 0x000131EC
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x00015014 File Offset: 0x00013214
		public unsafe int rowStride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_rowStride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_rowStride)) = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00015038 File Offset: 0x00013238
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x00015060 File Offset: 0x00013260
		public unsafe long timestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_timestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_timestamp)) = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00015084 File Offset: 0x00013284
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x000150AC File Offset: 0x000132AC
		public unsafe bool verticallyMirrored
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_verticallyMirrored);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_verticallyMirrored)) = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x000150D0 File Offset: 0x000132D0
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x00015104 File Offset: 0x00013304
		public unsafe Il2CppReferenceArray<CameraImage.Plane> planes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_planes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CameraImage.Plane>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_planes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0001512C File Offset: 0x0001332C
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x00015160 File Offset: 0x00013360
		public unsafe Il2CppStructArray<float> intrinsics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_intrinsics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_intrinsics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00015188 File Offset: 0x00013388
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x000151BC File Offset: 0x000133BC
		public unsafe Nullable<float> exposureBias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_exposureBias);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_exposureBias), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x000151E4 File Offset: 0x000133E4
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x00015218 File Offset: 0x00013418
		public unsafe Nullable<float> exposureDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_exposureDuration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_exposureDuration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00015240 File Offset: 0x00013440
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x00015274 File Offset: 0x00013474
		public unsafe Nullable<float> field_Public_Nullable_1_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_field_Public_Nullable_1_Single_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_field_Public_Nullable_1_Single_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0001529C File Offset: 0x0001349C
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x000152D0 File Offset: 0x000134D0
		public unsafe Nullable<float> focalLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_focalLength);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_focalLength), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x000152F8 File Offset: 0x000134F8
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x0001532C File Offset: 0x0001352C
		public unsafe Nullable<float> fNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_fNumber);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_fNumber), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x00015354 File Offset: 0x00013554
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x00015388 File Offset: 0x00013588
		public unsafe Nullable<float> brightness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_brightness);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_brightness), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x000153B0 File Offset: 0x000135B0
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x000153D8 File Offset: 0x000135D8
		public unsafe IntPtr nativeImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_nativeImage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.NativeFieldInfoPtr_nativeImage)) = value;
			}
		}

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeFieldInfoPtr_device;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeFieldInfoPtr_pixelBuffer;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeFieldInfoPtr_format;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeFieldInfoPtr_height;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeFieldInfoPtr_rowStride;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeFieldInfoPtr_timestamp;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeFieldInfoPtr_verticallyMirrored;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeFieldInfoPtr_planes;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeFieldInfoPtr_intrinsics;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeFieldInfoPtr_exposureBias;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeFieldInfoPtr_exposureDuration;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Nullable_1_Single_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeFieldInfoPtr_focalLength;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeFieldInfoPtr_fNumber;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeFieldInfoPtr_brightness;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeFieldInfoPtr_nativeImage;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_CameraImage_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CameraDevice_IntPtr_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_CameraDevice_NativeArray_1_Byte_Format_Int32_Int32_Int32_Int64_Boolean_Il2CppReferenceArray_1_Plane_Il2CppStructArray_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_Nullable_1_Single_IntPtr_0;

		// Token: 0x0200005B RID: 91
		public enum Format
		{
			// Token: 0x0400033F RID: 831
			Unknown,
			// Token: 0x04000340 RID: 832
			YCbCr420,
			// Token: 0x04000341 RID: 833
			RGBA8888,
			// Token: 0x04000342 RID: 834
			BGRA8888
		}

		// Token: 0x0200005C RID: 92
		public sealed class Plane : ValueType
		{
			// Token: 0x06000433 RID: 1075 RVA: 0x000153FC File Offset: 0x000135FC
			[CallerCount(0)]
			public unsafe Plane(NativeArray<byte> buffer, int width, int height, int rowStride, int pixelStride)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraImage.Plane>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rowStride;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelStride;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraImage.Plane.NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_Byte_Int32_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000434 RID: 1076 RVA: 0x000154B4 File Offset: 0x000136B4
			// Note: this type is marked as 'beforefieldinit'.
			static Plane()
			{
				Il2CppClassPointerStore<CameraImage.Plane>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraImage>.NativeClassPtr, "Plane");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraImage.Plane>.NativeClassPtr);
				CameraImage.Plane.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage.Plane>.NativeClassPtr, "buffer");
				CameraImage.Plane.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage.Plane>.NativeClassPtr, "width");
				CameraImage.Plane.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage.Plane>.NativeClassPtr, "height");
				CameraImage.Plane.NativeFieldInfoPtr_rowStride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage.Plane>.NativeClassPtr, "rowStride");
				CameraImage.Plane.NativeFieldInfoPtr_pixelStride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraImage.Plane>.NativeClassPtr, "pixelStride");
				CameraImage.Plane.NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_Byte_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraImage.Plane>.NativeClassPtr, 100663724);
			}

			// Token: 0x06000435 RID: 1077 RVA: 0x000033EF File Offset: 0x000015EF
			public Plane(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000436 RID: 1078 RVA: 0x00015557 File Offset: 0x00013757
			public Plane()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraImage.Plane>.NativeClassPtr))
			{
			}

			// Token: 0x17000131 RID: 305
			// (get) Token: 0x06000437 RID: 1079 RVA: 0x0001556C File Offset: 0x0001376C
			// (set) Token: 0x06000438 RID: 1080 RVA: 0x0001559E File Offset: 0x0001379E
			public NativeArray<byte> buffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.Plane.NativeFieldInfoPtr_buffer);
					return new NativeArray<byte>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<byte>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.Plane.NativeFieldInfoPtr_buffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<byte>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000132 RID: 306
			// (get) Token: 0x06000439 RID: 1081 RVA: 0x000155D4 File Offset: 0x000137D4
			// (set) Token: 0x0600043A RID: 1082 RVA: 0x000155FC File Offset: 0x000137FC
			public unsafe int width
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.Plane.NativeFieldInfoPtr_width);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.Plane.NativeFieldInfoPtr_width)) = value;
				}
			}

			// Token: 0x17000133 RID: 307
			// (get) Token: 0x0600043B RID: 1083 RVA: 0x00015620 File Offset: 0x00013820
			// (set) Token: 0x0600043C RID: 1084 RVA: 0x00015648 File Offset: 0x00013848
			public unsafe int height
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.Plane.NativeFieldInfoPtr_height);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.Plane.NativeFieldInfoPtr_height)) = value;
				}
			}

			// Token: 0x17000134 RID: 308
			// (get) Token: 0x0600043D RID: 1085 RVA: 0x0001566C File Offset: 0x0001386C
			// (set) Token: 0x0600043E RID: 1086 RVA: 0x00015694 File Offset: 0x00013894
			public unsafe int rowStride
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.Plane.NativeFieldInfoPtr_rowStride);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.Plane.NativeFieldInfoPtr_rowStride)) = value;
				}
			}

			// Token: 0x17000135 RID: 309
			// (get) Token: 0x0600043F RID: 1087 RVA: 0x000156B8 File Offset: 0x000138B8
			// (set) Token: 0x06000440 RID: 1088 RVA: 0x000156E0 File Offset: 0x000138E0
			public unsafe int pixelStride
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.Plane.NativeFieldInfoPtr_pixelStride);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraImage.Plane.NativeFieldInfoPtr_pixelStride)) = value;
				}
			}

			// Token: 0x04000343 RID: 835
			private static readonly IntPtr NativeFieldInfoPtr_buffer;

			// Token: 0x04000344 RID: 836
			private static readonly IntPtr NativeFieldInfoPtr_width;

			// Token: 0x04000345 RID: 837
			private static readonly IntPtr NativeFieldInfoPtr_height;

			// Token: 0x04000346 RID: 838
			private static readonly IntPtr NativeFieldInfoPtr_rowStride;

			// Token: 0x04000347 RID: 839
			private static readonly IntPtr NativeFieldInfoPtr_pixelStride;

			// Token: 0x04000348 RID: 840
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_Byte_Int32_Int32_Int32_Int32_0;
		}
	}
}
