using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Better.StreamingAssets.ZipArchive
{
	// Token: 0x020000A9 RID: 169
	public sealed class Zip64ExtraField : ValueType
	{
		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x00035184 File Offset: 0x00033384
		// (set) Token: 0x06000B56 RID: 2902 RVA: 0x000351D4 File Offset: 0x000333D4
		public unsafe Nullable<long> UncompressedSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64ExtraField.NativeMethodInfoPtr_get_UncompressedSize_Public_get_Nullable_1_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<long>(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040915, XrefRangeEnd = 1040917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64ExtraField.NativeMethodInfoPtr_set_UncompressedSize_Public_set_Void_Nullable_1_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x00035238 File Offset: 0x00033438
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x00035288 File Offset: 0x00033488
		public unsafe Nullable<long> CompressedSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64ExtraField.NativeMethodInfoPtr_get_CompressedSize_Public_get_Nullable_1_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<long>(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040917, XrefRangeEnd = 1040919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64ExtraField.NativeMethodInfoPtr_set_CompressedSize_Public_set_Void_Nullable_1_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x000352EC File Offset: 0x000334EC
		// (set) Token: 0x06000B5A RID: 2906 RVA: 0x0003533C File Offset: 0x0003353C
		public unsafe Nullable<long> LocalHeaderOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64ExtraField.NativeMethodInfoPtr_get_LocalHeaderOffset_Public_get_Nullable_1_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<long>(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040919, XrefRangeEnd = 1040921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64ExtraField.NativeMethodInfoPtr_set_LocalHeaderOffset_Public_set_Void_Nullable_1_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x000353A0 File Offset: 0x000335A0
		public unsafe Nullable<int> StartDiskNumber
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64ExtraField.NativeMethodInfoPtr_get_StartDiskNumber_Public_get_Nullable_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x000353F0 File Offset: 0x000335F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040921, XrefRangeEnd = 1040923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64ExtraField.NativeMethodInfoPtr_UpdateSize_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00035438 File Offset: 0x00033638
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1040938, RefRangeEnd = 1040939, XrefRangeStart = 1040923, XrefRangeEnd = 1040938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Zip64ExtraField GetJustZip64Block(Stream extraFieldStream, bool readUncompressedSize, bool readCompressedSize, bool readLocalHeaderOffset, bool readStartDiskNumber)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extraFieldStream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readUncompressedSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readCompressedSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readLocalHeaderOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readStartDiskNumber;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Zip64ExtraField.NativeMethodInfoPtr_GetJustZip64Block_Public_Static_Zip64ExtraField_Stream_Boolean_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Zip64ExtraField(intPtr);
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x000354D8 File Offset: 0x000336D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1040973, RefRangeEnd = 1040974, XrefRangeStart = 1040939, XrefRangeEnd = 1040973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetZip64BlockFromGenericExtraField(ZipGenericExtraField extraField, bool readUncompressedSize, bool readCompressedSize, bool readLocalHeaderOffset, bool readStartDiskNumber, out Zip64ExtraField zip64Block)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(extraField));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readUncompressedSize;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readCompressedSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readLocalHeaderOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readStartDiskNumber;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Zip64ExtraField.NativeMethodInfoPtr_TryGetZip64BlockFromGenericExtraField_Private_Static_Boolean_ZipGenericExtraField_Boolean_Boolean_Boolean_Boolean_byref_Zip64ExtraField_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			zip64Block = ((intPtr4 == 0) ? null : new Zip64ExtraField(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x000355B0 File Offset: 0x000337B0
		// Note: this type is marked as 'beforefieldinit'.
		static Zip64ExtraField()
		{
			Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets.ZipArchive", "Zip64ExtraField");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr);
			Zip64ExtraField.NativeFieldInfoPtr_OffsetToFirstField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, "OffsetToFirstField");
			Zip64ExtraField.NativeFieldInfoPtr_TagConstant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, "TagConstant");
			Zip64ExtraField.NativeFieldInfoPtr__size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, "_size");
			Zip64ExtraField.NativeFieldInfoPtr__uncompressedSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, "_uncompressedSize");
			Zip64ExtraField.NativeFieldInfoPtr__compressedSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, "_compressedSize");
			Zip64ExtraField.NativeFieldInfoPtr__localHeaderOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, "_localHeaderOffset");
			Zip64ExtraField.NativeFieldInfoPtr__startDiskNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, "_startDiskNumber");
			Zip64ExtraField.NativeMethodInfoPtr_get_UncompressedSize_Public_get_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, 100664479);
			Zip64ExtraField.NativeMethodInfoPtr_set_UncompressedSize_Public_set_Void_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, 100664480);
			Zip64ExtraField.NativeMethodInfoPtr_get_CompressedSize_Public_get_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, 100664481);
			Zip64ExtraField.NativeMethodInfoPtr_set_CompressedSize_Public_set_Void_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, 100664482);
			Zip64ExtraField.NativeMethodInfoPtr_get_LocalHeaderOffset_Public_get_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, 100664483);
			Zip64ExtraField.NativeMethodInfoPtr_set_LocalHeaderOffset_Public_set_Void_Nullable_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, 100664484);
			Zip64ExtraField.NativeMethodInfoPtr_get_StartDiskNumber_Public_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, 100664485);
			Zip64ExtraField.NativeMethodInfoPtr_UpdateSize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, 100664486);
			Zip64ExtraField.NativeMethodInfoPtr_GetJustZip64Block_Public_Static_Zip64ExtraField_Stream_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, 100664487);
			Zip64ExtraField.NativeMethodInfoPtr_TryGetZip64BlockFromGenericExtraField_Private_Static_Boolean_ZipGenericExtraField_Boolean_Boolean_Boolean_Boolean_byref_Zip64ExtraField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr, 100664488);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00002827 File Offset: 0x00000A27
		public Zip64ExtraField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x00035734 File Offset: 0x00033934
		public Zip64ExtraField()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Zip64ExtraField>.NativeClassPtr))
		{
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x00035748 File Offset: 0x00033948
		// (set) Token: 0x06000B63 RID: 2915 RVA: 0x00035766 File Offset: 0x00033966
		public unsafe static int OffsetToFirstField
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Zip64ExtraField.NativeFieldInfoPtr_OffsetToFirstField, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Zip64ExtraField.NativeFieldInfoPtr_OffsetToFirstField, (void*)(&value));
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x00035778 File Offset: 0x00033978
		// (set) Token: 0x06000B65 RID: 2917 RVA: 0x00035796 File Offset: 0x00033996
		public unsafe static ushort TagConstant
		{
			get
			{
				ushort num;
				IL2CPP.il2cpp_field_static_get_value(Zip64ExtraField.NativeFieldInfoPtr_TagConstant, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Zip64ExtraField.NativeFieldInfoPtr_TagConstant, (void*)(&value));
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x000357A8 File Offset: 0x000339A8
		// (set) Token: 0x06000B67 RID: 2919 RVA: 0x000357D0 File Offset: 0x000339D0
		public unsafe ushort _size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zip64ExtraField.NativeFieldInfoPtr__size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zip64ExtraField.NativeFieldInfoPtr__size)) = value;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x000357F4 File Offset: 0x000339F4
		// (set) Token: 0x06000B69 RID: 2921 RVA: 0x00035828 File Offset: 0x00033A28
		public unsafe Nullable<long> _uncompressedSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zip64ExtraField.NativeFieldInfoPtr__uncompressedSize);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zip64ExtraField.NativeFieldInfoPtr__uncompressedSize), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00035850 File Offset: 0x00033A50
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x00035884 File Offset: 0x00033A84
		public unsafe Nullable<long> _compressedSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zip64ExtraField.NativeFieldInfoPtr__compressedSize);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zip64ExtraField.NativeFieldInfoPtr__compressedSize), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x000358AC File Offset: 0x00033AAC
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x000358E0 File Offset: 0x00033AE0
		public unsafe Nullable<long> _localHeaderOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zip64ExtraField.NativeFieldInfoPtr__localHeaderOffset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<long>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zip64ExtraField.NativeFieldInfoPtr__localHeaderOffset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x00035908 File Offset: 0x00033B08
		// (set) Token: 0x06000B6F RID: 2927 RVA: 0x0003593C File Offset: 0x00033B3C
		public unsafe Nullable<int> _startDiskNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zip64ExtraField.NativeFieldInfoPtr__startDiskNumber);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Zip64ExtraField.NativeFieldInfoPtr__startDiskNumber), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040007F1 RID: 2033
		private static readonly IntPtr NativeFieldInfoPtr_OffsetToFirstField;

		// Token: 0x040007F2 RID: 2034
		private static readonly IntPtr NativeFieldInfoPtr_TagConstant;

		// Token: 0x040007F3 RID: 2035
		private static readonly IntPtr NativeFieldInfoPtr__size;

		// Token: 0x040007F4 RID: 2036
		private static readonly IntPtr NativeFieldInfoPtr__uncompressedSize;

		// Token: 0x040007F5 RID: 2037
		private static readonly IntPtr NativeFieldInfoPtr__compressedSize;

		// Token: 0x040007F6 RID: 2038
		private static readonly IntPtr NativeFieldInfoPtr__localHeaderOffset;

		// Token: 0x040007F7 RID: 2039
		private static readonly IntPtr NativeFieldInfoPtr__startDiskNumber;

		// Token: 0x040007F8 RID: 2040
		private static readonly IntPtr NativeMethodInfoPtr_get_UncompressedSize_Public_get_Nullable_1_Int64_0;

		// Token: 0x040007F9 RID: 2041
		private static readonly IntPtr NativeMethodInfoPtr_set_UncompressedSize_Public_set_Void_Nullable_1_Int64_0;

		// Token: 0x040007FA RID: 2042
		private static readonly IntPtr NativeMethodInfoPtr_get_CompressedSize_Public_get_Nullable_1_Int64_0;

		// Token: 0x040007FB RID: 2043
		private static readonly IntPtr NativeMethodInfoPtr_set_CompressedSize_Public_set_Void_Nullable_1_Int64_0;

		// Token: 0x040007FC RID: 2044
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalHeaderOffset_Public_get_Nullable_1_Int64_0;

		// Token: 0x040007FD RID: 2045
		private static readonly IntPtr NativeMethodInfoPtr_set_LocalHeaderOffset_Public_set_Void_Nullable_1_Int64_0;

		// Token: 0x040007FE RID: 2046
		private static readonly IntPtr NativeMethodInfoPtr_get_StartDiskNumber_Public_get_Nullable_1_Int32_0;

		// Token: 0x040007FF RID: 2047
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSize_Private_Void_0;

		// Token: 0x04000800 RID: 2048
		private static readonly IntPtr NativeMethodInfoPtr_GetJustZip64Block_Public_Static_Zip64ExtraField_Stream_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04000801 RID: 2049
		private static readonly IntPtr NativeMethodInfoPtr_TryGetZip64BlockFromGenericExtraField_Private_Static_Boolean_ZipGenericExtraField_Boolean_Boolean_Boolean_Boolean_byref_Zip64ExtraField_0;
	}
}
