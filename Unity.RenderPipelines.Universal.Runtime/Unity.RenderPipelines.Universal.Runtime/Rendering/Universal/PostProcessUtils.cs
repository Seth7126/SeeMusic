using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000121 RID: 289
	public static class PostProcessUtils : Object
	{
		// Token: 0x0600109A RID: 4250 RVA: 0x0004BBBC File Offset: 0x00049DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734509, XrefRangeEnd = 734521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ConfigureDithering(PostProcessData data, int index, Camera camera, Material material)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessUtils.NativeMethodInfoPtr_ConfigureDithering_Public_Static_Int32_PostProcessData_Int32_Camera_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600109B RID: 4251 RVA: 0x0004BC58 File Offset: 0x00049E58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 734530, RefRangeEnd = 734533, XrefRangeStart = 734521, XrefRangeEnd = 734530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ConfigureDithering(PostProcessData data, int index, int cameraPixelWidth, int cameraPixelHeight, Material material)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraPixelWidth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraPixelHeight;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessUtils.NativeMethodInfoPtr_ConfigureDithering_Public_Static_Int32_PostProcessData_Int32_Int32_Int32_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x0004BD04 File Offset: 0x00049F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734533, XrefRangeEnd = 734536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConfigureFilmGrain(PostProcessData data, FilmGrain settings, Camera camera, Material material)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessUtils.NativeMethodInfoPtr_ConfigureFilmGrain_Public_Static_Void_PostProcessData_FilmGrain_Camera_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x0004BD98 File Offset: 0x00049F98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 734554, RefRangeEnd = 734556, XrefRangeStart = 734536, XrefRangeEnd = 734554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConfigureFilmGrain(PostProcessData data, FilmGrain settings, int cameraPixelWidth, int cameraPixelHeight, Material material)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraPixelWidth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraPixelHeight;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(material);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessUtils.NativeMethodInfoPtr_ConfigureFilmGrain_Public_Static_Void_PostProcessData_FilmGrain_Int32_Int32_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x0004BE38 File Offset: 0x0004A038
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 734564, RefRangeEnd = 734571, XrefRangeStart = 734556, XrefRangeEnd = 734564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSourceSize(CommandBuffer cmd, RenderTextureDescriptor desc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PostProcessUtils.NativeMethodInfoPtr_SetSourceSize_Internal_Static_Void_CommandBuffer_RenderTextureDescriptor_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x0004BE98 File Offset: 0x0004A098
		// Note: this type is marked as 'beforefieldinit'.
		static PostProcessUtils()
		{
			Il2CppClassPointerStore<PostProcessUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "PostProcessUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessUtils>.NativeClassPtr);
			PostProcessUtils.NativeMethodInfoPtr_ConfigureDithering_Public_Static_Int32_PostProcessData_Int32_Camera_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessUtils>.NativeClassPtr, 100664903);
			PostProcessUtils.NativeMethodInfoPtr_ConfigureDithering_Public_Static_Int32_PostProcessData_Int32_Int32_Int32_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessUtils>.NativeClassPtr, 100664904);
			PostProcessUtils.NativeMethodInfoPtr_ConfigureFilmGrain_Public_Static_Void_PostProcessData_FilmGrain_Camera_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessUtils>.NativeClassPtr, 100664905);
			PostProcessUtils.NativeMethodInfoPtr_ConfigureFilmGrain_Public_Static_Void_PostProcessData_FilmGrain_Int32_Int32_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessUtils>.NativeClassPtr, 100664906);
			PostProcessUtils.NativeMethodInfoPtr_SetSourceSize_Internal_Static_Void_CommandBuffer_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PostProcessUtils>.NativeClassPtr, 100664907);
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public PostProcessUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000BEC RID: 3052
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureDithering_Public_Static_Int32_PostProcessData_Int32_Camera_Material_0;

		// Token: 0x04000BED RID: 3053
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureDithering_Public_Static_Int32_PostProcessData_Int32_Int32_Int32_Material_0;

		// Token: 0x04000BEE RID: 3054
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureFilmGrain_Public_Static_Void_PostProcessData_FilmGrain_Camera_Material_0;

		// Token: 0x04000BEF RID: 3055
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureFilmGrain_Public_Static_Void_PostProcessData_FilmGrain_Int32_Int32_Material_0;

		// Token: 0x04000BF0 RID: 3056
		private static readonly IntPtr NativeMethodInfoPtr_SetSourceSize_Internal_Static_Void_CommandBuffer_RenderTextureDescriptor_0;

		// Token: 0x02000122 RID: 290
		public static class ShaderConstants : Object
		{
			// Token: 0x060010A1 RID: 4257 RVA: 0x0004BF2C File Offset: 0x0004A12C
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderConstants()
			{
				Il2CppClassPointerStore<PostProcessUtils.ShaderConstants>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PostProcessUtils>.NativeClassPtr, "ShaderConstants");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PostProcessUtils.ShaderConstants>.NativeClassPtr);
				PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Grain_Texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessUtils.ShaderConstants>.NativeClassPtr, "_Grain_Texture");
				PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Grain_Params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessUtils.ShaderConstants>.NativeClassPtr, "_Grain_Params");
				PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Grain_TilingParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessUtils.ShaderConstants>.NativeClassPtr, "_Grain_TilingParams");
				PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__BlueNoise_Texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessUtils.ShaderConstants>.NativeClassPtr, "_BlueNoise_Texture");
				PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Dithering_Params = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessUtils.ShaderConstants>.NativeClassPtr, "_Dithering_Params");
				PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__SourceSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PostProcessUtils.ShaderConstants>.NativeClassPtr, "_SourceSize");
			}

			// Token: 0x060010A2 RID: 4258 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ShaderConstants(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005C2 RID: 1474
			// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0004BFD0 File Offset: 0x0004A1D0
			// (set) Token: 0x060010A4 RID: 4260 RVA: 0x0004BFEE File Offset: 0x0004A1EE
			public unsafe static int _Grain_Texture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Grain_Texture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Grain_Texture, (void*)(&value));
				}
			}

			// Token: 0x170005C3 RID: 1475
			// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0004C000 File Offset: 0x0004A200
			// (set) Token: 0x060010A6 RID: 4262 RVA: 0x0004C01E File Offset: 0x0004A21E
			public unsafe static int _Grain_Params
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Grain_Params, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Grain_Params, (void*)(&value));
				}
			}

			// Token: 0x170005C4 RID: 1476
			// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0004C030 File Offset: 0x0004A230
			// (set) Token: 0x060010A8 RID: 4264 RVA: 0x0004C04E File Offset: 0x0004A24E
			public unsafe static int _Grain_TilingParams
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Grain_TilingParams, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Grain_TilingParams, (void*)(&value));
				}
			}

			// Token: 0x170005C5 RID: 1477
			// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0004C060 File Offset: 0x0004A260
			// (set) Token: 0x060010AA RID: 4266 RVA: 0x0004C07E File Offset: 0x0004A27E
			public unsafe static int _BlueNoise_Texture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__BlueNoise_Texture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__BlueNoise_Texture, (void*)(&value));
				}
			}

			// Token: 0x170005C6 RID: 1478
			// (get) Token: 0x060010AB RID: 4267 RVA: 0x0004C090 File Offset: 0x0004A290
			// (set) Token: 0x060010AC RID: 4268 RVA: 0x0004C0AE File Offset: 0x0004A2AE
			public unsafe static int _Dithering_Params
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Dithering_Params, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__Dithering_Params, (void*)(&value));
				}
			}

			// Token: 0x170005C7 RID: 1479
			// (get) Token: 0x060010AD RID: 4269 RVA: 0x0004C0C0 File Offset: 0x0004A2C0
			// (set) Token: 0x060010AE RID: 4270 RVA: 0x0004C0DE File Offset: 0x0004A2DE
			public unsafe static int _SourceSize
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__SourceSize, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PostProcessUtils.ShaderConstants.NativeFieldInfoPtr__SourceSize, (void*)(&value));
				}
			}

			// Token: 0x04000BF1 RID: 3057
			private static readonly IntPtr NativeFieldInfoPtr__Grain_Texture;

			// Token: 0x04000BF2 RID: 3058
			private static readonly IntPtr NativeFieldInfoPtr__Grain_Params;

			// Token: 0x04000BF3 RID: 3059
			private static readonly IntPtr NativeFieldInfoPtr__Grain_TilingParams;

			// Token: 0x04000BF4 RID: 3060
			private static readonly IntPtr NativeFieldInfoPtr__BlueNoise_Texture;

			// Token: 0x04000BF5 RID: 3061
			private static readonly IntPtr NativeFieldInfoPtr__Dithering_Params;

			// Token: 0x04000BF6 RID: 3062
			private static readonly IntPtr NativeFieldInfoPtr__SourceSize;
		}
	}
}
