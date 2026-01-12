using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using VideoKit.Utilities;

namespace VideoKit.Devices.Outputs
{
	// Token: 0x02000063 RID: 99
	public sealed class PixelBufferOutput : CameraOutput
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00016A24 File Offset: 0x00014C24
		public unsafe NativeArray<byte> pixelBuffer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.NativeMethodInfoPtr_get_pixelBuffer_Public_get_NativeArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<byte>(intPtr);
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00016A70 File Offset: 0x00014C70
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x00016AC0 File Offset: 0x00014CC0
		public unsafe int width
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.NativeMethodInfoPtr_get_width_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.NativeMethodInfoPtr_set_width_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00016B14 File Offset: 0x00014D14
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x00016B64 File Offset: 0x00014D64
		public unsafe int height
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.NativeMethodInfoPtr_get_height_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.NativeMethodInfoPtr_set_height_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00016BB8 File Offset: 0x00014DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112033, XrefRangeEnd = 1112057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PixelBufferOutput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00016C04 File Offset: 0x00014E04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112057, XrefRangeEnd = 1112058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update(CameraImage image)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(image));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.NativeMethodInfoPtr_Update_Public_Virtual_Void_CameraImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00016C64 File Offset: 0x00014E64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1112083, RefRangeEnd = 1112085, XrefRangeStart = 1112058, XrefRangeEnd = 1112083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(CameraImage image, PixelBufferOutput.ConversionOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(image));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.NativeMethodInfoPtr_Update_Public_Void_CameraImage_ConversionOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00016CDC File Offset: 0x00014EDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112085, XrefRangeEnd = 1112099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00016D20 File Offset: 0x00014F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112099, XrefRangeEnd = 1112106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnsureCapacity(ref NativeArray<byte> buffer, int capacity)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.NativeMethodInfoPtr_EnsureCapacity_Private_Static_Void_byref_NativeArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00016D80 File Offset: 0x00014F80
		// Note: this type is marked as 'beforefieldinit'.
		static PixelBufferOutput()
		{
			Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices.Outputs", "PixelBufferOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr);
			PixelBufferOutput.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, "<width>k__BackingField");
			PixelBufferOutput.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, "<height>k__BackingField");
			PixelBufferOutput.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, "orientation");
			PixelBufferOutput.NativeFieldInfoPtr_lifecycleHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, "lifecycleHelper");
			PixelBufferOutput.NativeFieldInfoPtr_fence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, "fence");
			PixelBufferOutput.NativeFieldInfoPtr_convertedBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, "convertedBuffer");
			PixelBufferOutput.NativeFieldInfoPtr_tempBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, "tempBuffer");
			PixelBufferOutput.NativeFieldInfoPtr_OrientationSupport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, "OrientationSupport");
			PixelBufferOutput.NativeMethodInfoPtr_get_pixelBuffer_Public_get_NativeArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, 100663759);
			PixelBufferOutput.NativeMethodInfoPtr_get_width_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, 100663760);
			PixelBufferOutput.NativeMethodInfoPtr_set_width_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, 100663761);
			PixelBufferOutput.NativeMethodInfoPtr_get_height_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, 100663762);
			PixelBufferOutput.NativeMethodInfoPtr_set_height_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, 100663763);
			PixelBufferOutput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, 100663764);
			PixelBufferOutput.NativeMethodInfoPtr_Update_Public_Virtual_Void_CameraImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, 100663765);
			PixelBufferOutput.NativeMethodInfoPtr_Update_Public_Void_CameraImage_ConversionOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, 100663766);
			PixelBufferOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, 100663767);
			PixelBufferOutput.NativeMethodInfoPtr_EnsureCapacity_Private_Static_Void_byref_NativeArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, 100663768);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00016F18 File Offset: 0x00015118
		public PixelBufferOutput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00016F24 File Offset: 0x00015124
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x00016F4C File Offset: 0x0001514C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00016F70 File Offset: 0x00015170
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00016F98 File Offset: 0x00015198
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00016FBC File Offset: 0x000151BC
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x00016FE4 File Offset: 0x000151E4
		public unsafe ScreenOrientation orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_orientation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_orientation)) = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00017008 File Offset: 0x00015208
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x0001703C File Offset: 0x0001523C
		public unsafe LifecycleHelper lifecycleHelper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_lifecycleHelper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LifecycleHelper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_lifecycleHelper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00017064 File Offset: 0x00015264
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x00017098 File Offset: 0x00015298
		public unsafe global::Il2CppSystem.Object fence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_fence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_fence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x000170C0 File Offset: 0x000152C0
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x000170F2 File Offset: 0x000152F2
		public NativeArray<byte> convertedBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_convertedBuffer);
				return new NativeArray<byte>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<byte>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_convertedBuffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<byte>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00017128 File Offset: 0x00015328
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x0001715A File Offset: 0x0001535A
		public NativeArray<byte> tempBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_tempBuffer);
				return new NativeArray<byte>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<byte>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.NativeFieldInfoPtr_tempBuffer), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<byte>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00017190 File Offset: 0x00015390
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x000171BB File Offset: 0x000153BB
		public unsafe static List<RuntimePlatform> OrientationSupport
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(PixelBufferOutput.NativeFieldInfoPtr_OrientationSupport, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RuntimePlatform>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PixelBufferOutput.NativeFieldInfoPtr_OrientationSupport, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeFieldInfoPtr_orientation;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeFieldInfoPtr_lifecycleHelper;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeFieldInfoPtr_fence;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr_convertedBuffer;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeFieldInfoPtr_tempBuffer;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeFieldInfoPtr_OrientationSupport;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeMethodInfoPtr_get_pixelBuffer_Public_get_NativeArray_1_Byte_0;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_get_Int32_0;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeMethodInfoPtr_set_width_Private_set_Void_Int32_0;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_get_Int32_0;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeMethodInfoPtr_set_height_Private_set_Void_Int32_0;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_CameraImage_0;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_CameraImage_ConversionOptions_0;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr_EnsureCapacity_Private_Static_Void_byref_NativeArray_1_Byte_Int32_0;

		// Token: 0x02000064 RID: 100
		public class ConversionOptions : global::Il2CppSystem.Object
		{
			// Token: 0x0600049C RID: 1180 RVA: 0x000171D0 File Offset: 0x000153D0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConversionOptions()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PixelBufferOutput.ConversionOptions>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PixelBufferOutput.ConversionOptions.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600049D RID: 1181 RVA: 0x0001721C File Offset: 0x0001541C
			// Note: this type is marked as 'beforefieldinit'.
			static ConversionOptions()
			{
				Il2CppClassPointerStore<PixelBufferOutput.ConversionOptions>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PixelBufferOutput>.NativeClassPtr, "ConversionOptions");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PixelBufferOutput.ConversionOptions>.NativeClassPtr);
				PixelBufferOutput.ConversionOptions.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelBufferOutput.ConversionOptions>.NativeClassPtr, "orientation");
				PixelBufferOutput.ConversionOptions.NativeFieldInfoPtr_mirror = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PixelBufferOutput.ConversionOptions>.NativeClassPtr, "mirror");
				PixelBufferOutput.ConversionOptions.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PixelBufferOutput.ConversionOptions>.NativeClassPtr, 100663770);
			}

			// Token: 0x0600049E RID: 1182 RVA: 0x000030C0 File Offset: 0x000012C0
			public ConversionOptions(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000155 RID: 341
			// (get) Token: 0x0600049F RID: 1183 RVA: 0x00017284 File Offset: 0x00015484
			// (set) Token: 0x060004A0 RID: 1184 RVA: 0x000172AC File Offset: 0x000154AC
			public unsafe ScreenOrientation orientation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.ConversionOptions.NativeFieldInfoPtr_orientation);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.ConversionOptions.NativeFieldInfoPtr_orientation)) = value;
				}
			}

			// Token: 0x17000156 RID: 342
			// (get) Token: 0x060004A1 RID: 1185 RVA: 0x000172D0 File Offset: 0x000154D0
			// (set) Token: 0x060004A2 RID: 1186 RVA: 0x000172F8 File Offset: 0x000154F8
			public unsafe bool mirror
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.ConversionOptions.NativeFieldInfoPtr_mirror);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PixelBufferOutput.ConversionOptions.NativeFieldInfoPtr_mirror)) = value;
				}
			}

			// Token: 0x0400038F RID: 911
			private static readonly IntPtr NativeFieldInfoPtr_orientation;

			// Token: 0x04000390 RID: 912
			private static readonly IntPtr NativeFieldInfoPtr_mirror;

			// Token: 0x04000391 RID: 913
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
