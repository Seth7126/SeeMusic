using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x020009BA RID: 2490
	public class GraphicsFormatUtility : Object
	{
		// Token: 0x060034BD RID: 13501 RVA: 0x000AC148 File Offset: 0x000AA348
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 846780, RefRangeEnd = 846784, XrefRangeStart = 846778, XrefRangeEnd = 846780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetFormat(Texture texture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetFormat_Internal_Static_GraphicsFormat_Texture_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x000AC1A0 File Offset: 0x000AA3A0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 846789, RefRangeEnd = 846801, XrefRangeStart = 846784, XrefRangeEnd = 846789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetGraphicsFormat(TextureFormat format, bool isSRGB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSRGB;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_TextureFormat_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x000AC208 File Offset: 0x000AA408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846801, XrefRangeEnd = 846803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetGraphicsFormat_Native_TextureFormat(TextureFormat format, bool isSRGB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSRGB;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetGraphicsFormat_Native_TextureFormat_Private_Static_GraphicsFormat_TextureFormat_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x000AC270 File Offset: 0x000AA470
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846808, RefRangeEnd = 846809, XrefRangeStart = 846803, XrefRangeEnd = 846808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, bool isSRGB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSRGB;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_RenderTextureFormat_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x000AC2D8 File Offset: 0x000AA4D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846809, XrefRangeEnd = 846811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetGraphicsFormat_Native_RenderTextureFormat(RenderTextureFormat format, bool isSRGB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSRGB;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetGraphicsFormat_Native_RenderTextureFormat_Private_Static_GraphicsFormat_RenderTextureFormat_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x000AC340 File Offset: 0x000AA540
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846821, RefRangeEnd = 846823, XrefRangeStart = 846811, XrefRangeEnd = 846821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, RenderTextureReadWrite readWrite)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readWrite;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_RenderTextureFormat_RenderTextureReadWrite_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060034C3 RID: 13507 RVA: 0x000AC3A8 File Offset: 0x000AA5A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846823, XrefRangeEnd = 846825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetDepthStencilFormatFromBitsLegacy_Native(int minimumDepthBits)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minimumDepthBits;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetDepthStencilFormatFromBitsLegacy_Native_Private_Static_GraphicsFormat_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x000AC3FC File Offset: 0x000AA5FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846825, XrefRangeEnd = 846830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetDepthStencilFormat(int minimumDepthBits)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minimumDepthBits;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetDepthStencilFormat_Internal_Static_GraphicsFormat_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x000AC450 File Offset: 0x000AA650
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846832, RefRangeEnd = 846834, XrefRangeStart = 846830, XrefRangeEnd = 846832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetDepthBits(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetDepthBits_Public_Static_Int32_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x000AC4A4 File Offset: 0x000AA6A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 846852, RefRangeEnd = 846855, XrefRangeStart = 846834, XrefRangeEnd = 846852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetDepthStencilFormat(int minimumDepthBits, int minimumStencilBits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minimumDepthBits;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimumStencilBits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetDepthStencilFormat_Public_Static_GraphicsFormat_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x000AC50C File Offset: 0x000AA70C
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 846857, RefRangeEnd = 846876, XrefRangeStart = 846855, XrefRangeEnd = 846857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSRGBFormat(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_IsSRGBFormat_Public_Static_Boolean_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034C8 RID: 13512 RVA: 0x000AC560 File Offset: 0x000AA760
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846878, RefRangeEnd = 846879, XrefRangeStart = 846876, XrefRangeEnd = 846878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetSRGBFormat(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetSRGBFormat_Public_Static_GraphicsFormat_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x000AC5B4 File Offset: 0x000AA7B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846881, RefRangeEnd = 846883, XrefRangeStart = 846879, XrefRangeEnd = 846881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat GetLinearFormat(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetLinearFormat_Public_Static_GraphicsFormat_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x000AC608 File Offset: 0x000AA808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846883, XrefRangeEnd = 846885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderTextureFormat GetRenderTextureFormat(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetRenderTextureFormat_Public_Static_RenderTextureFormat_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x000AC65C File Offset: 0x000AA85C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 846887, RefRangeEnd = 846891, XrefRangeStart = 846885, XrefRangeEnd = 846887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetComponentCount(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetComponentCount_Public_Static_UInt32_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034CC RID: 13516 RVA: 0x000AC6B0 File Offset: 0x000AA8B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846893, RefRangeEnd = 846894, XrefRangeStart = 846891, XrefRangeEnd = 846893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFormatString(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetFormatString_Public_Static_String_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x000AC700 File Offset: 0x000AA900
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846896, RefRangeEnd = 846897, XrefRangeStart = 846894, XrefRangeEnd = 846896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsCompressedTextureFormat(TextureFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_IsCompressedTextureFormat_Internal_Static_Boolean_TextureFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034CE RID: 13518 RVA: 0x000AC754 File Offset: 0x000AA954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846897, XrefRangeEnd = 846899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanDecompressFormat(GraphicsFormat format, bool wholeImage)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wholeImage;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_CanDecompressFormat_Private_Static_Boolean_GraphicsFormat_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060034CF RID: 13519 RVA: 0x000AC7BC File Offset: 0x000AA9BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 846904, RefRangeEnd = 846905, XrefRangeStart = 846899, XrefRangeEnd = 846904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanDecompressFormat(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_CanDecompressFormat_Internal_Static_Boolean_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034D0 RID: 13520 RVA: 0x000AC810 File Offset: 0x000AAA10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846907, RefRangeEnd = 846909, XrefRangeStart = 846905, XrefRangeEnd = 846907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAlphaOnlyFormat(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_IsAlphaOnlyFormat_Public_Static_Boolean_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034D1 RID: 13521 RVA: 0x000AC864 File Offset: 0x000AAA64
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 846911, RefRangeEnd = 846914, XrefRangeStart = 846909, XrefRangeEnd = 846911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDepthFormat(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_IsDepthFormat_Public_Static_Boolean_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034D2 RID: 13522 RVA: 0x000AC8B8 File Offset: 0x000AAAB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846930, RefRangeEnd = 846932, XrefRangeStart = 846914, XrefRangeEnd = 846930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsStencilFormat(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_IsStencilFormat_Public_Static_Boolean_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x000AC90C File Offset: 0x000AAB0C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 846934, RefRangeEnd = 846939, XrefRangeStart = 846932, XrefRangeEnd = 846934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPVRTCFormat(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_IsPVRTCFormat_Public_Static_Boolean_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x000AC960 File Offset: 0x000AAB60
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 846939, RefRangeEnd = 846947, XrefRangeStart = 846939, XrefRangeEnd = 846939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsCrunchFormat(TextureFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_IsCrunchFormat_Public_Static_Boolean_TextureFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x000AC9B4 File Offset: 0x000AABB4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 846949, RefRangeEnd = 846953, XrefRangeStart = 846947, XrefRangeEnd = 846949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Rendering.FormatSwizzle GetSwizzleR(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetSwizzleR_Public_Static_FormatSwizzle_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x000ACA08 File Offset: 0x000AAC08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846955, RefRangeEnd = 846957, XrefRangeStart = 846953, XrefRangeEnd = 846955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Rendering.FormatSwizzle GetSwizzleG(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetSwizzleG_Public_Static_FormatSwizzle_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x000ACA5C File Offset: 0x000AAC5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846959, RefRangeEnd = 846961, XrefRangeStart = 846957, XrefRangeEnd = 846959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Rendering.FormatSwizzle GetSwizzleB(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetSwizzleB_Public_Static_FormatSwizzle_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x000ACAB0 File Offset: 0x000AACB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846963, RefRangeEnd = 846965, XrefRangeStart = 846961, XrefRangeEnd = 846963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.Rendering.FormatSwizzle GetSwizzleA(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetSwizzleA_Public_Static_FormatSwizzle_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034D9 RID: 13529 RVA: 0x000ACB04 File Offset: 0x000AAD04
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 846967, RefRangeEnd = 846970, XrefRangeStart = 846965, XrefRangeEnd = 846967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetBlockSize(GraphicsFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicsFormatUtility.NativeMethodInfoPtr_GetBlockSize_Public_Static_UInt32_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x000ACB58 File Offset: 0x000AAD58
		// Note: this type is marked as 'beforefieldinit'.
		static GraphicsFormatUtility()
		{
			Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Experimental.Rendering", "GraphicsFormatUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr);
			GraphicsFormatUtility.NativeFieldInfoPtr_tableNoStencil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, "tableNoStencil");
			GraphicsFormatUtility.NativeFieldInfoPtr_tableStencil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, "tableStencil");
			GraphicsFormatUtility.NativeMethodInfoPtr_GetFormat_Internal_Static_GraphicsFormat_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667243);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_TextureFormat_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667244);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetGraphicsFormat_Native_TextureFormat_Private_Static_GraphicsFormat_TextureFormat_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667245);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_RenderTextureFormat_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667246);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetGraphicsFormat_Native_RenderTextureFormat_Private_Static_GraphicsFormat_RenderTextureFormat_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667247);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_RenderTextureFormat_RenderTextureReadWrite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667248);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetDepthStencilFormatFromBitsLegacy_Native_Private_Static_GraphicsFormat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667249);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetDepthStencilFormat_Internal_Static_GraphicsFormat_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667250);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetDepthBits_Public_Static_Int32_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667251);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetDepthStencilFormat_Public_Static_GraphicsFormat_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667252);
			GraphicsFormatUtility.NativeMethodInfoPtr_IsSRGBFormat_Public_Static_Boolean_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667253);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetSRGBFormat_Public_Static_GraphicsFormat_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667254);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetLinearFormat_Public_Static_GraphicsFormat_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667255);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetRenderTextureFormat_Public_Static_RenderTextureFormat_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667256);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetComponentCount_Public_Static_UInt32_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667257);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetFormatString_Public_Static_String_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667258);
			GraphicsFormatUtility.NativeMethodInfoPtr_IsCompressedTextureFormat_Internal_Static_Boolean_TextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667259);
			GraphicsFormatUtility.NativeMethodInfoPtr_CanDecompressFormat_Private_Static_Boolean_GraphicsFormat_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667260);
			GraphicsFormatUtility.NativeMethodInfoPtr_CanDecompressFormat_Internal_Static_Boolean_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667261);
			GraphicsFormatUtility.NativeMethodInfoPtr_IsAlphaOnlyFormat_Public_Static_Boolean_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667262);
			GraphicsFormatUtility.NativeMethodInfoPtr_IsDepthFormat_Public_Static_Boolean_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667263);
			GraphicsFormatUtility.NativeMethodInfoPtr_IsStencilFormat_Public_Static_Boolean_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667264);
			GraphicsFormatUtility.NativeMethodInfoPtr_IsPVRTCFormat_Public_Static_Boolean_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667265);
			GraphicsFormatUtility.NativeMethodInfoPtr_IsCrunchFormat_Public_Static_Boolean_TextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667266);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetSwizzleR_Public_Static_FormatSwizzle_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667267);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetSwizzleG_Public_Static_FormatSwizzle_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667268);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetSwizzleB_Public_Static_FormatSwizzle_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667269);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetSwizzleA_Public_Static_FormatSwizzle_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667270);
			GraphicsFormatUtility.NativeMethodInfoPtr_GetBlockSize_Public_Static_UInt32_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicsFormatUtility>.NativeClassPtr, 100667271);
			GraphicsFormatUtility.GetTextureFormat_Native_GraphicsFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.GetTextureFormat_Native_GraphicsFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::GetTextureFormat_Native_GraphicsFormat");
			GraphicsFormatUtility.IsSwizzleFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsSwizzleFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsSwizzleFormat");
			GraphicsFormatUtility.GetColorComponentCountDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.GetColorComponentCountDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::GetColorComponentCount");
			GraphicsFormatUtility.GetAlphaComponentCountDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.GetAlphaComponentCountDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::GetAlphaComponentCount");
			GraphicsFormatUtility.IsCompressedFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsCompressedFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsCompressedFormat");
			GraphicsFormatUtility.IsPackedFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsPackedFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsPackedFormat");
			GraphicsFormatUtility.Is16BitPackedFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.Is16BitPackedFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::Is16BitPackedFormat");
			GraphicsFormatUtility.ConvertToAlphaFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.ConvertToAlphaFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::ConvertToAlphaFormat");
			GraphicsFormatUtility.IsAlphaTestFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsAlphaTestFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsAlphaTestFormat");
			GraphicsFormatUtility.HasAlphaChannelDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.HasAlphaChannelDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::HasAlphaChannel");
			GraphicsFormatUtility.IsIEEE754FormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsIEEE754FormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsIEEE754Format");
			GraphicsFormatUtility.IsFloatFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsFloatFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsFloatFormat");
			GraphicsFormatUtility.IsHalfFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsHalfFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsHalfFormat");
			GraphicsFormatUtility.IsUnsignedFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsUnsignedFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsUnsignedFormat");
			GraphicsFormatUtility.IsSignedFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsSignedFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsSignedFormat");
			GraphicsFormatUtility.IsNormFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsNormFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsNormFormat");
			GraphicsFormatUtility.IsUNormFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsUNormFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsUNormFormat");
			GraphicsFormatUtility.IsSNormFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsSNormFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsSNormFormat");
			GraphicsFormatUtility.IsIntegerFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsIntegerFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsIntegerFormat");
			GraphicsFormatUtility.IsUIntFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsUIntFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsUIntFormat");
			GraphicsFormatUtility.IsSIntFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsSIntFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsSIntFormat");
			GraphicsFormatUtility.IsXRFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsXRFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsXRFormat");
			GraphicsFormatUtility.IsDXTCFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsDXTCFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsDXTCFormat");
			GraphicsFormatUtility.IsRGTCFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsRGTCFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsRGTCFormat");
			GraphicsFormatUtility.IsBPTCFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsBPTCFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsBPTCFormat");
			GraphicsFormatUtility.IsBCFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsBCFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsBCFormat");
			GraphicsFormatUtility.IsETCFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsETCFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsETCFormat");
			GraphicsFormatUtility.IsEACFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsEACFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsEACFormat");
			GraphicsFormatUtility.IsASTCFormatDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.IsASTCFormatDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::IsASTCFormat");
			GraphicsFormatUtility.GetBlockWidthDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.GetBlockWidthDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::GetBlockWidth");
			GraphicsFormatUtility.GetBlockHeightDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.GetBlockHeightDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::GetBlockHeight");
			GraphicsFormatUtility.ComputeMipmapSize_Native_2DDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.ComputeMipmapSize_Native_2DDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::ComputeMipmapSize_Native_2D");
			GraphicsFormatUtility.ComputeMipmapSize_Native_3DDelegateField = IL2CPP.ResolveICall<GraphicsFormatUtility.ComputeMipmapSize_Native_3DDelegate>("UnityEngine.Experimental.Rendering.GraphicsFormatUtility::ComputeMipmapSize_Native_3D");
		}

		// Token: 0x060034DB RID: 13531 RVA: 0x000039F2 File Offset: 0x00001BF2
		public GraphicsFormatUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x060034DC RID: 13532 RVA: 0x000ACFE4 File Offset: 0x000AB1E4
		// (set) Token: 0x060034DD RID: 13533 RVA: 0x000AD00F File Offset: 0x000AB20F
		public unsafe static Il2CppStructArray<GraphicsFormat> tableNoStencil
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GraphicsFormatUtility.NativeFieldInfoPtr_tableNoStencil, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GraphicsFormat>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GraphicsFormatUtility.NativeFieldInfoPtr_tableNoStencil, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x060034DE RID: 13534 RVA: 0x000AD024 File Offset: 0x000AB224
		// (set) Token: 0x060034DF RID: 13535 RVA: 0x000AD04F File Offset: 0x000AB24F
		public unsafe static Il2CppStructArray<GraphicsFormat> tableStencil
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GraphicsFormatUtility.NativeFieldInfoPtr_tableStencil, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<GraphicsFormat>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GraphicsFormatUtility.NativeFieldInfoPtr_tableStencil, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060034E0 RID: 13536 RVA: 0x000AD064 File Offset: 0x000AB264
		public static TextureFormat GetTextureFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.GetTextureFormat_Native_GraphicsFormat(format);
		}

		// Token: 0x060034E1 RID: 13537 RVA: 0x000AD07C File Offset: 0x000AB27C
		public static TextureFormat GetTextureFormat_Native_GraphicsFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.GetTextureFormat_Native_GraphicsFormatDelegateField(format);
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x000AD08C File Offset: 0x000AB28C
		public static bool IsSwizzleFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsSwizzleFormatDelegateField(format);
		}

		// Token: 0x060034E3 RID: 13539 RVA: 0x000AD09C File Offset: 0x000AB29C
		public static uint GetColorComponentCount(GraphicsFormat format)
		{
			return GraphicsFormatUtility.GetColorComponentCountDelegateField(format);
		}

		// Token: 0x060034E4 RID: 13540 RVA: 0x000AD0AC File Offset: 0x000AB2AC
		public static uint GetAlphaComponentCount(GraphicsFormat format)
		{
			return GraphicsFormatUtility.GetAlphaComponentCountDelegateField(format);
		}

		// Token: 0x060034E5 RID: 13541 RVA: 0x000AD0BC File Offset: 0x000AB2BC
		public static bool IsCompressedFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsCompressedFormatDelegateField(format);
		}

		// Token: 0x060034E6 RID: 13542 RVA: 0x000AD0CC File Offset: 0x000AB2CC
		public static bool IsPackedFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsPackedFormatDelegateField(format);
		}

		// Token: 0x060034E7 RID: 13543 RVA: 0x000AD0DC File Offset: 0x000AB2DC
		public static bool Is16BitPackedFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.Is16BitPackedFormatDelegateField(format);
		}

		// Token: 0x060034E8 RID: 13544 RVA: 0x000AD0EC File Offset: 0x000AB2EC
		public static GraphicsFormat ConvertToAlphaFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.ConvertToAlphaFormatDelegateField(format);
		}

		// Token: 0x060034E9 RID: 13545 RVA: 0x000AD0FC File Offset: 0x000AB2FC
		public static bool IsAlphaTestFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsAlphaTestFormatDelegateField(format);
		}

		// Token: 0x060034EA RID: 13546 RVA: 0x000AD10C File Offset: 0x000AB30C
		public static bool HasAlphaChannel(GraphicsFormat format)
		{
			return GraphicsFormatUtility.HasAlphaChannelDelegateField(format);
		}

		// Token: 0x060034EB RID: 13547 RVA: 0x000AD11C File Offset: 0x000AB31C
		public static bool IsIEEE754Format(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsIEEE754FormatDelegateField(format);
		}

		// Token: 0x060034EC RID: 13548 RVA: 0x000AD12C File Offset: 0x000AB32C
		public static bool IsFloatFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsFloatFormatDelegateField(format);
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x000AD13C File Offset: 0x000AB33C
		public static bool IsHalfFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsHalfFormatDelegateField(format);
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x000AD14C File Offset: 0x000AB34C
		public static bool IsUnsignedFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsUnsignedFormatDelegateField(format);
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x000AD15C File Offset: 0x000AB35C
		public static bool IsSignedFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsSignedFormatDelegateField(format);
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x000AD16C File Offset: 0x000AB36C
		public static bool IsNormFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsNormFormatDelegateField(format);
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x000AD17C File Offset: 0x000AB37C
		public static bool IsUNormFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsUNormFormatDelegateField(format);
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x000AD18C File Offset: 0x000AB38C
		public static bool IsSNormFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsSNormFormatDelegateField(format);
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x000AD19C File Offset: 0x000AB39C
		public static bool IsIntegerFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsIntegerFormatDelegateField(format);
		}

		// Token: 0x060034F4 RID: 13556 RVA: 0x000AD1AC File Offset: 0x000AB3AC
		public static bool IsUIntFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsUIntFormatDelegateField(format);
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x000AD1BC File Offset: 0x000AB3BC
		public static bool IsSIntFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsSIntFormatDelegateField(format);
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x000AD1CC File Offset: 0x000AB3CC
		public static bool IsXRFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsXRFormatDelegateField(format);
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x000AD1DC File Offset: 0x000AB3DC
		public static bool IsDXTCFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsDXTCFormatDelegateField(format);
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x000AD1EC File Offset: 0x000AB3EC
		public static bool IsRGTCFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsRGTCFormatDelegateField(format);
		}

		// Token: 0x060034F9 RID: 13561 RVA: 0x000AD1FC File Offset: 0x000AB3FC
		public static bool IsBPTCFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsBPTCFormatDelegateField(format);
		}

		// Token: 0x060034FA RID: 13562 RVA: 0x000AD20C File Offset: 0x000AB40C
		public static bool IsBCFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsBCFormatDelegateField(format);
		}

		// Token: 0x060034FB RID: 13563 RVA: 0x000AD21C File Offset: 0x000AB41C
		public static bool IsETCFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsETCFormatDelegateField(format);
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x000AD22C File Offset: 0x000AB42C
		public static bool IsEACFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsEACFormatDelegateField(format);
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x000AD23C File Offset: 0x000AB43C
		public static bool IsASTCFormat(GraphicsFormat format)
		{
			return GraphicsFormatUtility.IsASTCFormatDelegateField(format);
		}

		// Token: 0x060034FE RID: 13566 RVA: 0x000AD24C File Offset: 0x000AB44C
		public static uint GetBlockWidth(GraphicsFormat format)
		{
			return GraphicsFormatUtility.GetBlockWidthDelegateField(format);
		}

		// Token: 0x060034FF RID: 13567 RVA: 0x000AD25C File Offset: 0x000AB45C
		public static uint GetBlockHeight(GraphicsFormat format)
		{
			return GraphicsFormatUtility.GetBlockHeightDelegateField(format);
		}

		// Token: 0x06003500 RID: 13568 RVA: 0x000AD26C File Offset: 0x000AB46C
		public static uint ComputeMipmapSize(int width, int height, GraphicsFormat format)
		{
			return GraphicsFormatUtility.ComputeMipmapSize_Native_2D(width, height, format);
		}

		// Token: 0x06003501 RID: 13569 RVA: 0x000AD286 File Offset: 0x000AB486
		public static uint ComputeMipmapSize_Native_2D(int width, int height, GraphicsFormat format)
		{
			return GraphicsFormatUtility.ComputeMipmapSize_Native_2DDelegateField(width, height, format);
		}

		// Token: 0x06003502 RID: 13570 RVA: 0x000AD2A0 File Offset: 0x000AB4A0
		public static uint ComputeMipmapSize(int width, int height, int depth, GraphicsFormat format)
		{
			return GraphicsFormatUtility.ComputeMipmapSize_Native_3D(width, height, depth, format);
		}

		// Token: 0x06003503 RID: 13571 RVA: 0x000AD2BB File Offset: 0x000AB4BB
		public static uint ComputeMipmapSize_Native_3D(int width, int height, int depth, GraphicsFormat format)
		{
			return GraphicsFormatUtility.ComputeMipmapSize_Native_3DDelegateField(width, height, depth, format);
		}

		// Token: 0x040022D2 RID: 8914
		private static readonly IntPtr NativeFieldInfoPtr_tableNoStencil;

		// Token: 0x040022D3 RID: 8915
		private static readonly IntPtr NativeFieldInfoPtr_tableStencil;

		// Token: 0x040022D4 RID: 8916
		private static readonly IntPtr NativeMethodInfoPtr_GetFormat_Internal_Static_GraphicsFormat_Texture_0;

		// Token: 0x040022D5 RID: 8917
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_TextureFormat_Boolean_0;

		// Token: 0x040022D6 RID: 8918
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsFormat_Native_TextureFormat_Private_Static_GraphicsFormat_TextureFormat_Boolean_0;

		// Token: 0x040022D7 RID: 8919
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_RenderTextureFormat_Boolean_0;

		// Token: 0x040022D8 RID: 8920
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsFormat_Native_RenderTextureFormat_Private_Static_GraphicsFormat_RenderTextureFormat_Boolean_0;

		// Token: 0x040022D9 RID: 8921
		private static readonly IntPtr NativeMethodInfoPtr_GetGraphicsFormat_Public_Static_GraphicsFormat_RenderTextureFormat_RenderTextureReadWrite_0;

		// Token: 0x040022DA RID: 8922
		private static readonly IntPtr NativeMethodInfoPtr_GetDepthStencilFormatFromBitsLegacy_Native_Private_Static_GraphicsFormat_Int32_0;

		// Token: 0x040022DB RID: 8923
		private static readonly IntPtr NativeMethodInfoPtr_GetDepthStencilFormat_Internal_Static_GraphicsFormat_Int32_0;

		// Token: 0x040022DC RID: 8924
		private static readonly IntPtr NativeMethodInfoPtr_GetDepthBits_Public_Static_Int32_GraphicsFormat_0;

		// Token: 0x040022DD RID: 8925
		private static readonly IntPtr NativeMethodInfoPtr_GetDepthStencilFormat_Public_Static_GraphicsFormat_Int32_Int32_0;

		// Token: 0x040022DE RID: 8926
		private static readonly IntPtr NativeMethodInfoPtr_IsSRGBFormat_Public_Static_Boolean_GraphicsFormat_0;

		// Token: 0x040022DF RID: 8927
		private static readonly IntPtr NativeMethodInfoPtr_GetSRGBFormat_Public_Static_GraphicsFormat_GraphicsFormat_0;

		// Token: 0x040022E0 RID: 8928
		private static readonly IntPtr NativeMethodInfoPtr_GetLinearFormat_Public_Static_GraphicsFormat_GraphicsFormat_0;

		// Token: 0x040022E1 RID: 8929
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderTextureFormat_Public_Static_RenderTextureFormat_GraphicsFormat_0;

		// Token: 0x040022E2 RID: 8930
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentCount_Public_Static_UInt32_GraphicsFormat_0;

		// Token: 0x040022E3 RID: 8931
		private static readonly IntPtr NativeMethodInfoPtr_GetFormatString_Public_Static_String_GraphicsFormat_0;

		// Token: 0x040022E4 RID: 8932
		private static readonly IntPtr NativeMethodInfoPtr_IsCompressedTextureFormat_Internal_Static_Boolean_TextureFormat_0;

		// Token: 0x040022E5 RID: 8933
		private static readonly IntPtr NativeMethodInfoPtr_CanDecompressFormat_Private_Static_Boolean_GraphicsFormat_Boolean_0;

		// Token: 0x040022E6 RID: 8934
		private static readonly IntPtr NativeMethodInfoPtr_CanDecompressFormat_Internal_Static_Boolean_GraphicsFormat_0;

		// Token: 0x040022E7 RID: 8935
		private static readonly IntPtr NativeMethodInfoPtr_IsAlphaOnlyFormat_Public_Static_Boolean_GraphicsFormat_0;

		// Token: 0x040022E8 RID: 8936
		private static readonly IntPtr NativeMethodInfoPtr_IsDepthFormat_Public_Static_Boolean_GraphicsFormat_0;

		// Token: 0x040022E9 RID: 8937
		private static readonly IntPtr NativeMethodInfoPtr_IsStencilFormat_Public_Static_Boolean_GraphicsFormat_0;

		// Token: 0x040022EA RID: 8938
		private static readonly IntPtr NativeMethodInfoPtr_IsPVRTCFormat_Public_Static_Boolean_GraphicsFormat_0;

		// Token: 0x040022EB RID: 8939
		private static readonly IntPtr NativeMethodInfoPtr_IsCrunchFormat_Public_Static_Boolean_TextureFormat_0;

		// Token: 0x040022EC RID: 8940
		private static readonly IntPtr NativeMethodInfoPtr_GetSwizzleR_Public_Static_FormatSwizzle_GraphicsFormat_0;

		// Token: 0x040022ED RID: 8941
		private static readonly IntPtr NativeMethodInfoPtr_GetSwizzleG_Public_Static_FormatSwizzle_GraphicsFormat_0;

		// Token: 0x040022EE RID: 8942
		private static readonly IntPtr NativeMethodInfoPtr_GetSwizzleB_Public_Static_FormatSwizzle_GraphicsFormat_0;

		// Token: 0x040022EF RID: 8943
		private static readonly IntPtr NativeMethodInfoPtr_GetSwizzleA_Public_Static_FormatSwizzle_GraphicsFormat_0;

		// Token: 0x040022F0 RID: 8944
		private static readonly IntPtr NativeMethodInfoPtr_GetBlockSize_Public_Static_UInt32_GraphicsFormat_0;

		// Token: 0x040022F1 RID: 8945
		private static readonly GraphicsFormatUtility.GetTextureFormat_Native_GraphicsFormatDelegate GetTextureFormat_Native_GraphicsFormatDelegateField;

		// Token: 0x040022F2 RID: 8946
		private static readonly GraphicsFormatUtility.IsSwizzleFormatDelegate IsSwizzleFormatDelegateField;

		// Token: 0x040022F3 RID: 8947
		private static readonly GraphicsFormatUtility.GetColorComponentCountDelegate GetColorComponentCountDelegateField;

		// Token: 0x040022F4 RID: 8948
		private static readonly GraphicsFormatUtility.GetAlphaComponentCountDelegate GetAlphaComponentCountDelegateField;

		// Token: 0x040022F5 RID: 8949
		private static readonly GraphicsFormatUtility.IsCompressedFormatDelegate IsCompressedFormatDelegateField;

		// Token: 0x040022F6 RID: 8950
		private static readonly GraphicsFormatUtility.IsPackedFormatDelegate IsPackedFormatDelegateField;

		// Token: 0x040022F7 RID: 8951
		private static readonly GraphicsFormatUtility.Is16BitPackedFormatDelegate Is16BitPackedFormatDelegateField;

		// Token: 0x040022F8 RID: 8952
		private static readonly GraphicsFormatUtility.ConvertToAlphaFormatDelegate ConvertToAlphaFormatDelegateField;

		// Token: 0x040022F9 RID: 8953
		private static readonly GraphicsFormatUtility.IsAlphaTestFormatDelegate IsAlphaTestFormatDelegateField;

		// Token: 0x040022FA RID: 8954
		private static readonly GraphicsFormatUtility.HasAlphaChannelDelegate HasAlphaChannelDelegateField;

		// Token: 0x040022FB RID: 8955
		private static readonly GraphicsFormatUtility.IsIEEE754FormatDelegate IsIEEE754FormatDelegateField;

		// Token: 0x040022FC RID: 8956
		private static readonly GraphicsFormatUtility.IsFloatFormatDelegate IsFloatFormatDelegateField;

		// Token: 0x040022FD RID: 8957
		private static readonly GraphicsFormatUtility.IsHalfFormatDelegate IsHalfFormatDelegateField;

		// Token: 0x040022FE RID: 8958
		private static readonly GraphicsFormatUtility.IsUnsignedFormatDelegate IsUnsignedFormatDelegateField;

		// Token: 0x040022FF RID: 8959
		private static readonly GraphicsFormatUtility.IsSignedFormatDelegate IsSignedFormatDelegateField;

		// Token: 0x04002300 RID: 8960
		private static readonly GraphicsFormatUtility.IsNormFormatDelegate IsNormFormatDelegateField;

		// Token: 0x04002301 RID: 8961
		private static readonly GraphicsFormatUtility.IsUNormFormatDelegate IsUNormFormatDelegateField;

		// Token: 0x04002302 RID: 8962
		private static readonly GraphicsFormatUtility.IsSNormFormatDelegate IsSNormFormatDelegateField;

		// Token: 0x04002303 RID: 8963
		private static readonly GraphicsFormatUtility.IsIntegerFormatDelegate IsIntegerFormatDelegateField;

		// Token: 0x04002304 RID: 8964
		private static readonly GraphicsFormatUtility.IsUIntFormatDelegate IsUIntFormatDelegateField;

		// Token: 0x04002305 RID: 8965
		private static readonly GraphicsFormatUtility.IsSIntFormatDelegate IsSIntFormatDelegateField;

		// Token: 0x04002306 RID: 8966
		private static readonly GraphicsFormatUtility.IsXRFormatDelegate IsXRFormatDelegateField;

		// Token: 0x04002307 RID: 8967
		private static readonly GraphicsFormatUtility.IsDXTCFormatDelegate IsDXTCFormatDelegateField;

		// Token: 0x04002308 RID: 8968
		private static readonly GraphicsFormatUtility.IsRGTCFormatDelegate IsRGTCFormatDelegateField;

		// Token: 0x04002309 RID: 8969
		private static readonly GraphicsFormatUtility.IsBPTCFormatDelegate IsBPTCFormatDelegateField;

		// Token: 0x0400230A RID: 8970
		private static readonly GraphicsFormatUtility.IsBCFormatDelegate IsBCFormatDelegateField;

		// Token: 0x0400230B RID: 8971
		private static readonly GraphicsFormatUtility.IsETCFormatDelegate IsETCFormatDelegateField;

		// Token: 0x0400230C RID: 8972
		private static readonly GraphicsFormatUtility.IsEACFormatDelegate IsEACFormatDelegateField;

		// Token: 0x0400230D RID: 8973
		private static readonly GraphicsFormatUtility.IsASTCFormatDelegate IsASTCFormatDelegateField;

		// Token: 0x0400230E RID: 8974
		private static readonly GraphicsFormatUtility.GetBlockWidthDelegate GetBlockWidthDelegateField;

		// Token: 0x0400230F RID: 8975
		private static readonly GraphicsFormatUtility.GetBlockHeightDelegate GetBlockHeightDelegateField;

		// Token: 0x04002310 RID: 8976
		private static readonly GraphicsFormatUtility.ComputeMipmapSize_Native_2DDelegate ComputeMipmapSize_Native_2DDelegateField;

		// Token: 0x04002311 RID: 8977
		private static readonly GraphicsFormatUtility.ComputeMipmapSize_Native_3DDelegate ComputeMipmapSize_Native_3DDelegateField;

		// Token: 0x020009BB RID: 2491
		// (Invoke) Token: 0x06003505 RID: 13573
		private delegate TextureFormat GetTextureFormat_Native_GraphicsFormatDelegate(GraphicsFormat format);

		// Token: 0x020009BC RID: 2492
		// (Invoke) Token: 0x06003507 RID: 13575
		private delegate bool IsSwizzleFormatDelegate(GraphicsFormat format);

		// Token: 0x020009BD RID: 2493
		// (Invoke) Token: 0x06003509 RID: 13577
		private delegate uint GetColorComponentCountDelegate(GraphicsFormat format);

		// Token: 0x020009BE RID: 2494
		// (Invoke) Token: 0x0600350B RID: 13579
		private delegate uint GetAlphaComponentCountDelegate(GraphicsFormat format);

		// Token: 0x020009BF RID: 2495
		// (Invoke) Token: 0x0600350D RID: 13581
		private delegate bool IsCompressedFormatDelegate(GraphicsFormat format);

		// Token: 0x020009C0 RID: 2496
		// (Invoke) Token: 0x0600350F RID: 13583
		private delegate bool IsPackedFormatDelegate(GraphicsFormat format);

		// Token: 0x020009C1 RID: 2497
		// (Invoke) Token: 0x06003511 RID: 13585
		private delegate bool Is16BitPackedFormatDelegate(GraphicsFormat format);

		// Token: 0x020009C2 RID: 2498
		// (Invoke) Token: 0x06003513 RID: 13587
		private delegate GraphicsFormat ConvertToAlphaFormatDelegate(GraphicsFormat format);

		// Token: 0x020009C3 RID: 2499
		// (Invoke) Token: 0x06003515 RID: 13589
		private delegate bool IsAlphaTestFormatDelegate(GraphicsFormat format);

		// Token: 0x020009C4 RID: 2500
		// (Invoke) Token: 0x06003517 RID: 13591
		private delegate bool HasAlphaChannelDelegate(GraphicsFormat format);

		// Token: 0x020009C5 RID: 2501
		// (Invoke) Token: 0x06003519 RID: 13593
		private delegate bool IsIEEE754FormatDelegate(GraphicsFormat format);

		// Token: 0x020009C6 RID: 2502
		// (Invoke) Token: 0x0600351B RID: 13595
		private delegate bool IsFloatFormatDelegate(GraphicsFormat format);

		// Token: 0x020009C7 RID: 2503
		// (Invoke) Token: 0x0600351D RID: 13597
		private delegate bool IsHalfFormatDelegate(GraphicsFormat format);

		// Token: 0x020009C8 RID: 2504
		// (Invoke) Token: 0x0600351F RID: 13599
		private delegate bool IsUnsignedFormatDelegate(GraphicsFormat format);

		// Token: 0x020009C9 RID: 2505
		// (Invoke) Token: 0x06003521 RID: 13601
		private delegate bool IsSignedFormatDelegate(GraphicsFormat format);

		// Token: 0x020009CA RID: 2506
		// (Invoke) Token: 0x06003523 RID: 13603
		private delegate bool IsNormFormatDelegate(GraphicsFormat format);

		// Token: 0x020009CB RID: 2507
		// (Invoke) Token: 0x06003525 RID: 13605
		private delegate bool IsUNormFormatDelegate(GraphicsFormat format);

		// Token: 0x020009CC RID: 2508
		// (Invoke) Token: 0x06003527 RID: 13607
		private delegate bool IsSNormFormatDelegate(GraphicsFormat format);

		// Token: 0x020009CD RID: 2509
		// (Invoke) Token: 0x06003529 RID: 13609
		private delegate bool IsIntegerFormatDelegate(GraphicsFormat format);

		// Token: 0x020009CE RID: 2510
		// (Invoke) Token: 0x0600352B RID: 13611
		private delegate bool IsUIntFormatDelegate(GraphicsFormat format);

		// Token: 0x020009CF RID: 2511
		// (Invoke) Token: 0x0600352D RID: 13613
		private delegate bool IsSIntFormatDelegate(GraphicsFormat format);

		// Token: 0x020009D0 RID: 2512
		// (Invoke) Token: 0x0600352F RID: 13615
		private delegate bool IsXRFormatDelegate(GraphicsFormat format);

		// Token: 0x020009D1 RID: 2513
		// (Invoke) Token: 0x06003531 RID: 13617
		private delegate bool IsDXTCFormatDelegate(GraphicsFormat format);

		// Token: 0x020009D2 RID: 2514
		// (Invoke) Token: 0x06003533 RID: 13619
		private delegate bool IsRGTCFormatDelegate(GraphicsFormat format);

		// Token: 0x020009D3 RID: 2515
		// (Invoke) Token: 0x06003535 RID: 13621
		private delegate bool IsBPTCFormatDelegate(GraphicsFormat format);

		// Token: 0x020009D4 RID: 2516
		// (Invoke) Token: 0x06003537 RID: 13623
		private delegate bool IsBCFormatDelegate(GraphicsFormat format);

		// Token: 0x020009D5 RID: 2517
		// (Invoke) Token: 0x06003539 RID: 13625
		private delegate bool IsETCFormatDelegate(GraphicsFormat format);

		// Token: 0x020009D6 RID: 2518
		// (Invoke) Token: 0x0600353B RID: 13627
		private delegate bool IsEACFormatDelegate(GraphicsFormat format);

		// Token: 0x020009D7 RID: 2519
		// (Invoke) Token: 0x0600353D RID: 13629
		private delegate bool IsASTCFormatDelegate(GraphicsFormat format);

		// Token: 0x020009D8 RID: 2520
		// (Invoke) Token: 0x0600353F RID: 13631
		private delegate uint GetBlockWidthDelegate(GraphicsFormat format);

		// Token: 0x020009D9 RID: 2521
		// (Invoke) Token: 0x06003541 RID: 13633
		private delegate uint GetBlockHeightDelegate(GraphicsFormat format);

		// Token: 0x020009DA RID: 2522
		// (Invoke) Token: 0x06003543 RID: 13635
		private delegate uint ComputeMipmapSize_Native_2DDelegate(int width, int height, GraphicsFormat format);

		// Token: 0x020009DB RID: 2523
		// (Invoke) Token: 0x06003545 RID: 13637
		private delegate uint ComputeMipmapSize_Native_3DDelegate(int width, int height, int depth, GraphicsFormat format);
	}
}
