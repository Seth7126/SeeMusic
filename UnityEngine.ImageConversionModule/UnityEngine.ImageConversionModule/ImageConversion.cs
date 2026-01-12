using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Collections;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	public static class ImageConversion : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1183683, RefRangeEnd = 1183685, XrefRangeStart = 1183681, XrefRangeEnd = 1183683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> EncodeToTGA(this Texture2D tex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageConversion.NativeMethodInfoPtr_EncodeToTGA_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020B0 File Offset: 0x000002B0
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 1183687, RefRangeEnd = 1183715, XrefRangeStart = 1183685, XrefRangeEnd = 1183687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> EncodeToPNG(this Texture2D tex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageConversion.NativeMethodInfoPtr_EncodeToPNG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002110 File Offset: 0x00000310
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1183717, RefRangeEnd = 1183722, XrefRangeStart = 1183715, XrefRangeEnd = 1183717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> EncodeToJPG(this Texture2D tex, int quality)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quality;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageConversion.NativeMethodInfoPtr_EncodeToJPG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002184 File Offset: 0x00000384
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1183724, RefRangeEnd = 1183727, XrefRangeStart = 1183722, XrefRangeEnd = 1183724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> EncodeToJPG(this Texture2D tex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageConversion.NativeMethodInfoPtr_EncodeToJPG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021E4 File Offset: 0x000003E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183727, XrefRangeEnd = 1183729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> EncodeToEXR(this Texture2D tex, Texture2D.EXRFlags flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageConversion.NativeMethodInfoPtr_EncodeToEXR_Public_Static_Il2CppStructArray_1_Byte_Texture2D_EXRFlags_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002258 File Offset: 0x00000458
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1183731, RefRangeEnd = 1183734, XrefRangeStart = 1183729, XrefRangeEnd = 1183731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> EncodeToEXR(this Texture2D tex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageConversion.NativeMethodInfoPtr_EncodeToEXR_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022B8 File Offset: 0x000004B8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1183736, RefRangeEnd = 1183740, XrefRangeStart = 1183734, XrefRangeEnd = 1183736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool LoadImage(this Texture2D tex, Il2CppStructArray<byte> data, bool markNonReadable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref markNonReadable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageConversion.NativeMethodInfoPtr_LoadImage_Public_Static_Boolean_Texture2D_Il2CppStructArray_1_Byte_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000233C File Offset: 0x0000053C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1183742, RefRangeEnd = 1183747, XrefRangeStart = 1183740, XrefRangeEnd = 1183742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool LoadImage(this Texture2D tex, Il2CppStructArray<byte> data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tex);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageConversion.NativeMethodInfoPtr_LoadImage_Public_Static_Boolean_Texture2D_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000023AC File Offset: 0x000005AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183751, RefRangeEnd = 1183752, XrefRangeStart = 1183747, XrefRangeEnd = 1183751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NativeArray<byte> EncodeNativeArrayToJPG<T>(NativeArray<T> input, GraphicsFormat format, uint width, uint height, uint rowBytes = 0U, int quality = 75) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(input));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rowBytes;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quality;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageConversion.MethodInfoStoreGeneric_EncodeNativeArrayToJPG_Public_Static_NativeArray_1_Byte_NativeArray_1_T_GraphicsFormat_UInt32_UInt32_UInt32_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeArray<byte>(intPtr);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002464 File Offset: 0x00000664
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1183758, RefRangeEnd = 1183759, XrefRangeStart = 1183752, XrefRangeEnd = 1183758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void* UnsafeEncodeNativeArrayToJPG(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes = 0U, int quality = 75)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sizeInBytes;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rowBytes;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quality;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageConversion.NativeMethodInfoPtr_UnsafeEncodeNativeArrayToJPG_Private_Static_ptr_Void_ptr_Void_byref_Int32_GraphicsFormat_UInt32_UInt32_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<void*>(intPtr3) : null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002538 File Offset: 0x00000738
		// Note: this type is marked as 'beforefieldinit'.
		static ImageConversion()
		{
			Il2CppClassPointerStore<ImageConversion>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.ImageConversionModule.dll", "UnityEngine", "ImageConversion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr);
			ImageConversion.NativeMethodInfoPtr_EncodeToTGA_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr, 100663297);
			ImageConversion.NativeMethodInfoPtr_EncodeToPNG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr, 100663298);
			ImageConversion.NativeMethodInfoPtr_EncodeToJPG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr, 100663299);
			ImageConversion.NativeMethodInfoPtr_EncodeToJPG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr, 100663300);
			ImageConversion.NativeMethodInfoPtr_EncodeToEXR_Public_Static_Il2CppStructArray_1_Byte_Texture2D_EXRFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr, 100663301);
			ImageConversion.NativeMethodInfoPtr_EncodeToEXR_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr, 100663302);
			ImageConversion.NativeMethodInfoPtr_LoadImage_Public_Static_Boolean_Texture2D_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr, 100663303);
			ImageConversion.NativeMethodInfoPtr_LoadImage_Public_Static_Boolean_Texture2D_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr, 100663304);
			ImageConversion.NativeMethodInfoPtr_EncodeNativeArrayToJPG_Public_Static_NativeArray_1_Byte_NativeArray_1_T_GraphicsFormat_UInt32_UInt32_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr, 100663305);
			ImageConversion.NativeMethodInfoPtr_UnsafeEncodeNativeArrayToJPG_Private_Static_ptr_Void_ptr_Void_byref_Int32_GraphicsFormat_UInt32_UInt32_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageConversion>.NativeClassPtr, 100663306);
			ImageConversion.GetEnableLegacyPngGammaRuntimeLoadBehaviorDelegateField = IL2CPP.ResolveICall<ImageConversion.GetEnableLegacyPngGammaRuntimeLoadBehaviorDelegate>("UnityEngine.ImageConversion::GetEnableLegacyPngGammaRuntimeLoadBehavior");
			ImageConversion.SetEnableLegacyPngGammaRuntimeLoadBehaviorDelegateField = IL2CPP.ResolveICall<ImageConversion.SetEnableLegacyPngGammaRuntimeLoadBehaviorDelegate>("UnityEngine.ImageConversion::SetEnableLegacyPngGammaRuntimeLoadBehavior");
			ImageConversion.EncodeArrayToTGADelegateField = IL2CPP.ResolveICall<ImageConversion.EncodeArrayToTGADelegate>("UnityEngine.ImageConversion::EncodeArrayToTGA");
			ImageConversion.EncodeArrayToPNGDelegateField = IL2CPP.ResolveICall<ImageConversion.EncodeArrayToPNGDelegate>("UnityEngine.ImageConversion::EncodeArrayToPNG");
			ImageConversion.EncodeArrayToJPGDelegateField = IL2CPP.ResolveICall<ImageConversion.EncodeArrayToJPGDelegate>("UnityEngine.ImageConversion::EncodeArrayToJPG");
			ImageConversion.EncodeArrayToEXRDelegateField = IL2CPP.ResolveICall<ImageConversion.EncodeArrayToEXRDelegate>("UnityEngine.ImageConversion::EncodeArrayToEXR");
			ImageConversion.UnsafeEncodeNativeArrayToTGADelegateField = IL2CPP.ResolveICall<ImageConversion.UnsafeEncodeNativeArrayToTGADelegate>("UnityEngine.ImageConversion::UnsafeEncodeNativeArrayToTGA");
			ImageConversion.UnsafeEncodeNativeArrayToPNGDelegateField = IL2CPP.ResolveICall<ImageConversion.UnsafeEncodeNativeArrayToPNGDelegate>("UnityEngine.ImageConversion::UnsafeEncodeNativeArrayToPNG");
			ImageConversion.UnsafeEncodeNativeArrayToEXRDelegateField = IL2CPP.ResolveICall<ImageConversion.UnsafeEncodeNativeArrayToEXRDelegate>("UnityEngine.ImageConversion::UnsafeEncodeNativeArrayToEXR");
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000026B7 File Offset: 0x000008B7
		public ImageConversion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000026C0 File Offset: 0x000008C0
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000026D7 File Offset: 0x000008D7
		public static bool EnableLegacyPngGammaRuntimeLoadBehavior
		{
			get
			{
				return ImageConversion.GetEnableLegacyPngGammaRuntimeLoadBehavior();
			}
			set
			{
				ImageConversion.SetEnableLegacyPngGammaRuntimeLoadBehavior(value);
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000026E1 File Offset: 0x000008E1
		public static bool GetEnableLegacyPngGammaRuntimeLoadBehavior()
		{
			return ImageConversion.GetEnableLegacyPngGammaRuntimeLoadBehaviorDelegateField();
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000026ED File Offset: 0x000008ED
		public static void SetEnableLegacyPngGammaRuntimeLoadBehavior(bool enable)
		{
			ImageConversion.SetEnableLegacyPngGammaRuntimeLoadBehaviorDelegateField(enable);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002700 File Offset: 0x00000900
		public static Il2CppStructArray<byte> EncodeArrayToTGA(Array array, GraphicsFormat format, uint width, uint height, [Optional] uint rowBytes)
		{
			IntPtr intPtr = ImageConversion.EncodeArrayToTGADelegateField(IL2CPP.Il2CppObjectBaseToPtr(array), format, width, height, rowBytes);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002748 File Offset: 0x00000948
		public static Il2CppStructArray<byte> EncodeArrayToPNG(Array array, GraphicsFormat format, uint width, uint height, [Optional] uint rowBytes)
		{
			IntPtr intPtr = ImageConversion.EncodeArrayToPNGDelegateField(IL2CPP.Il2CppObjectBaseToPtr(array), format, width, height, rowBytes);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002790 File Offset: 0x00000990
		public static Il2CppStructArray<byte> EncodeArrayToJPG(Array array, GraphicsFormat format, uint width, uint height, [Optional] uint rowBytes, [Optional] int quality)
		{
			IntPtr intPtr = ImageConversion.EncodeArrayToJPGDelegateField(IL2CPP.Il2CppObjectBaseToPtr(array), format, width, height, rowBytes, quality);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000027DC File Offset: 0x000009DC
		public static Il2CppStructArray<byte> EncodeArrayToEXR(Array array, GraphicsFormat format, uint width, uint height, [Optional] uint rowBytes, [Optional] Texture2D.EXRFlags flags)
		{
			IntPtr intPtr = ImageConversion.EncodeArrayToEXRDelegateField(IL2CPP.Il2CppObjectBaseToPtr(array), format, width, height, rowBytes, flags);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002828 File Offset: 0x00000A28
		public unsafe static void* UnsafeEncodeNativeArrayToTGA(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, [Optional] uint rowBytes)
		{
			IntPtr intPtr = ImageConversion.UnsafeEncodeNativeArrayToTGADelegateField(IL2CPP.Il2CppObjectBaseToPtr(array), ref sizeInBytes, format, width, height, rowBytes);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002874 File Offset: 0x00000A74
		public unsafe static void* UnsafeEncodeNativeArrayToPNG(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, [Optional] uint rowBytes)
		{
			IntPtr intPtr = ImageConversion.UnsafeEncodeNativeArrayToPNGDelegateField(IL2CPP.Il2CppObjectBaseToPtr(array), ref sizeInBytes, format, width, height, rowBytes);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000028C0 File Offset: 0x00000AC0
		public unsafe static void* UnsafeEncodeNativeArrayToEXR(void* array, ref int sizeInBytes, GraphicsFormat format, uint width, uint height, [Optional] uint rowBytes, [Optional] Texture2D.EXRFlags flags)
		{
			IntPtr intPtr = ImageConversion.UnsafeEncodeNativeArrayToEXRDelegateField(IL2CPP.Il2CppObjectBaseToPtr(array), ref sizeInBytes, format, width, height, rowBytes, flags);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr_EncodeToTGA_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_EncodeToPNG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_EncodeToJPG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_Int32_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_EncodeToJPG_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_EncodeToEXR_Public_Static_Il2CppStructArray_1_Byte_Texture2D_EXRFlags_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_EncodeToEXR_Public_Static_Il2CppStructArray_1_Byte_Texture2D_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_LoadImage_Public_Static_Boolean_Texture2D_Il2CppStructArray_1_Byte_Boolean_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_LoadImage_Public_Static_Boolean_Texture2D_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_EncodeNativeArrayToJPG_Public_Static_NativeArray_1_Byte_NativeArray_1_T_GraphicsFormat_UInt32_UInt32_UInt32_Int32_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeEncodeNativeArrayToJPG_Private_Static_ptr_Void_ptr_Void_byref_Int32_GraphicsFormat_UInt32_UInt32_UInt32_Int32_0;

		// Token: 0x0400000B RID: 11
		private static readonly ImageConversion.GetEnableLegacyPngGammaRuntimeLoadBehaviorDelegate GetEnableLegacyPngGammaRuntimeLoadBehaviorDelegateField;

		// Token: 0x0400000C RID: 12
		private static readonly ImageConversion.SetEnableLegacyPngGammaRuntimeLoadBehaviorDelegate SetEnableLegacyPngGammaRuntimeLoadBehaviorDelegateField;

		// Token: 0x0400000D RID: 13
		private static readonly ImageConversion.EncodeArrayToTGADelegate EncodeArrayToTGADelegateField;

		// Token: 0x0400000E RID: 14
		private static readonly ImageConversion.EncodeArrayToPNGDelegate EncodeArrayToPNGDelegateField;

		// Token: 0x0400000F RID: 15
		private static readonly ImageConversion.EncodeArrayToJPGDelegate EncodeArrayToJPGDelegateField;

		// Token: 0x04000010 RID: 16
		private static readonly ImageConversion.EncodeArrayToEXRDelegate EncodeArrayToEXRDelegateField;

		// Token: 0x04000011 RID: 17
		private static readonly ImageConversion.UnsafeEncodeNativeArrayToTGADelegate UnsafeEncodeNativeArrayToTGADelegateField;

		// Token: 0x04000012 RID: 18
		private static readonly ImageConversion.UnsafeEncodeNativeArrayToPNGDelegate UnsafeEncodeNativeArrayToPNGDelegateField;

		// Token: 0x04000013 RID: 19
		private static readonly ImageConversion.UnsafeEncodeNativeArrayToEXRDelegate UnsafeEncodeNativeArrayToEXRDelegateField;

		// Token: 0x02000003 RID: 3
		private sealed class MethodInfoStoreGeneric_EncodeNativeArrayToJPG_Public_Static_NativeArray_1_Byte_NativeArray_1_T_GraphicsFormat_UInt32_UInt32_UInt32_Int32_0<T>
		{
			// Token: 0x04000014 RID: 20
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ImageConversion.NativeMethodInfoPtr_EncodeNativeArrayToJPG_Public_Static_NativeArray_1_Byte_NativeArray_1_T_GraphicsFormat_UInt32_UInt32_UInt32_Int32_0, Il2CppClassPointerStore<ImageConversion>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x0600001A RID: 26
		private delegate bool GetEnableLegacyPngGammaRuntimeLoadBehaviorDelegate();

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600001C RID: 28
		private delegate void SetEnableLegacyPngGammaRuntimeLoadBehaviorDelegate(bool enable);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x0600001E RID: 30
		private delegate IntPtr EncodeArrayToTGADelegate(IntPtr array, GraphicsFormat format, uint width, uint height, uint rowBytes);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000020 RID: 32
		private delegate IntPtr EncodeArrayToPNGDelegate(IntPtr array, GraphicsFormat format, uint width, uint height, uint rowBytes);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000022 RID: 34
		private delegate IntPtr EncodeArrayToJPGDelegate(IntPtr array, GraphicsFormat format, uint width, uint height, uint rowBytes, int quality);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000024 RID: 36
		private delegate IntPtr EncodeArrayToEXRDelegate(IntPtr array, GraphicsFormat format, uint width, uint height, uint rowBytes, Texture2D.EXRFlags flags);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000026 RID: 38
		private delegate IntPtr UnsafeEncodeNativeArrayToTGADelegate(IntPtr array, IntPtr sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000028 RID: 40
		private delegate IntPtr UnsafeEncodeNativeArrayToPNGDelegate(IntPtr array, IntPtr sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600002A RID: 42
		private delegate IntPtr UnsafeEncodeNativeArrayToEXRDelegate(IntPtr array, IntPtr sizeInBytes, GraphicsFormat format, uint width, uint height, uint rowBytes, Texture2D.EXRFlags flags);
	}
}
