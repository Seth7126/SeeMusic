using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.Profiling.Experimental
{
	// Token: 0x020006B8 RID: 1720
	public sealed class DebugScreenCapture : ValueType
	{
		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060023E3 RID: 9187 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060023D4 RID: 9172 RVA: 0x000722F8 File Offset: 0x000704F8
		public unsafe Unity.Collections.NativeArray<byte> rawImageDataReference
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 722967, RefRangeEnd = 722978, XrefRangeStart = 722967, XrefRangeEnd = 722978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugScreenCapture.NativeMethodInfoPtr_set_rawImageDataReference_Public_set_Void_NativeArray_1_Byte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060023E4 RID: 9188 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060023D5 RID: 9173 RVA: 0x0007235C File Offset: 0x0007055C
		public unsafe TextureFormat imageFormat
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugScreenCapture.NativeMethodInfoPtr_set_imageFormat_Public_set_Void_TextureFormat_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060023E5 RID: 9189 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060023D6 RID: 9174 RVA: 0x000723B8 File Offset: 0x000705B8
		public unsafe int width
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugScreenCapture.NativeMethodInfoPtr_set_width_Public_set_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060023E6 RID: 9190 RVA: 0x0000386C File Offset: 0x00001A6C
		// (set) Token: 0x060023D7 RID: 9175 RVA: 0x00072414 File Offset: 0x00070614
		public unsafe int height
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugScreenCapture.NativeMethodInfoPtr_set_height_Public_set_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x00072470 File Offset: 0x00070670
		// Note: this type is marked as 'beforefieldinit'.
		static DebugScreenCapture()
		{
			Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Profiling.Experimental", "DebugScreenCapture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr);
			DebugScreenCapture.NativeFieldInfoPtr_field_Private_NativeArray_1_Byte_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr, "<rawImageDataReference>k__BackingField");
			DebugScreenCapture.NativeFieldInfoPtr_field_Private_TextureFormat_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr, "<imageFormat>k__BackingField");
			DebugScreenCapture.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr, "<width>k__BackingField");
			DebugScreenCapture.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr, "<height>k__BackingField");
			DebugScreenCapture.NativeMethodInfoPtr_set_rawImageDataReference_Public_set_Void_NativeArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr, 100665979);
			DebugScreenCapture.NativeMethodInfoPtr_set_imageFormat_Public_set_Void_TextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr, 100665980);
			DebugScreenCapture.NativeMethodInfoPtr_set_width_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr, 100665981);
			DebugScreenCapture.NativeMethodInfoPtr_set_height_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr, 100665982);
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x00004B12 File Offset: 0x00002D12
		public DebugScreenCapture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x00072540 File Offset: 0x00070740
		public DebugScreenCapture()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugScreenCapture>.NativeClassPtr))
		{
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x060023DB RID: 9179 RVA: 0x00072554 File Offset: 0x00070754
		// (set) Token: 0x060023DC RID: 9180 RVA: 0x00072586 File Offset: 0x00070786
		public Unity.Collections.NativeArray<byte> field_Private_NativeArray_1_Byte_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugScreenCapture.NativeFieldInfoPtr_field_Private_NativeArray_1_Byte_0);
				return new Unity.Collections.NativeArray<byte>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Unity.Collections.NativeArray<byte>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugScreenCapture.NativeFieldInfoPtr_field_Private_NativeArray_1_Byte_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Unity.Collections.NativeArray<byte>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x060023DD RID: 9181 RVA: 0x000725BC File Offset: 0x000707BC
		// (set) Token: 0x060023DE RID: 9182 RVA: 0x000725E4 File Offset: 0x000707E4
		public unsafe TextureFormat field_Private_TextureFormat_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugScreenCapture.NativeFieldInfoPtr_field_Private_TextureFormat_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugScreenCapture.NativeFieldInfoPtr_field_Private_TextureFormat_0)) = value;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x060023DF RID: 9183 RVA: 0x00072608 File Offset: 0x00070808
		// (set) Token: 0x060023E0 RID: 9184 RVA: 0x00072630 File Offset: 0x00070830
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugScreenCapture.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugScreenCapture.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x060023E1 RID: 9185 RVA: 0x00072654 File Offset: 0x00070854
		// (set) Token: 0x060023E2 RID: 9186 RVA: 0x0007267C File Offset: 0x0007087C
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugScreenCapture.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugScreenCapture.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x04001604 RID: 5636
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_NativeArray_1_Byte_0;

		// Token: 0x04001605 RID: 5637
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TextureFormat_0;

		// Token: 0x04001606 RID: 5638
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04001607 RID: 5639
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04001608 RID: 5640
		private static readonly IntPtr NativeMethodInfoPtr_set_rawImageDataReference_Public_set_Void_NativeArray_1_Byte_0;

		// Token: 0x04001609 RID: 5641
		private static readonly IntPtr NativeMethodInfoPtr_set_imageFormat_Public_set_Void_TextureFormat_0;

		// Token: 0x0400160A RID: 5642
		private static readonly IntPtr NativeMethodInfoPtr_set_width_Public_set_Void_Int32_0;

		// Token: 0x0400160B RID: 5643
		private static readonly IntPtr NativeMethodInfoPtr_set_height_Public_set_Void_Int32_0;
	}
}
