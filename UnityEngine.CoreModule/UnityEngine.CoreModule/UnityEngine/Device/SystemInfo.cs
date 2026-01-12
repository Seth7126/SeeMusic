using System;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace UnityEngine.Device
{
	// Token: 0x02000C33 RID: 3123
	public static class SystemInfo
	{
		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06003B9D RID: 15261 RVA: 0x000B4785 File Offset: 0x000B2985
		public static float batteryLevel
		{
			get
			{
				return SystemInfo.batteryLevel;
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06003B9E RID: 15262 RVA: 0x000B478C File Offset: 0x000B298C
		public static BatteryStatus batteryStatus
		{
			get
			{
				return SystemInfo.batteryStatus;
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06003B9F RID: 15263 RVA: 0x000B4793 File Offset: 0x000B2993
		public static string operatingSystem
		{
			get
			{
				return SystemInfo.operatingSystem;
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06003BA0 RID: 15264 RVA: 0x000B479A File Offset: 0x000B299A
		public static OperatingSystemFamily operatingSystemFamily
		{
			get
			{
				return SystemInfo.operatingSystemFamily;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06003BA1 RID: 15265 RVA: 0x000B47A1 File Offset: 0x000B29A1
		public static string processorType
		{
			get
			{
				return SystemInfo.processorType;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06003BA2 RID: 15266 RVA: 0x000B47A8 File Offset: 0x000B29A8
		public static int processorFrequency
		{
			get
			{
				return SystemInfo.processorFrequency;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06003BA3 RID: 15267 RVA: 0x000B47AF File Offset: 0x000B29AF
		public static int processorCount
		{
			get
			{
				return SystemInfo.processorCount;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06003BA4 RID: 15268 RVA: 0x000B47B6 File Offset: 0x000B29B6
		public static int systemMemorySize
		{
			get
			{
				return SystemInfo.systemMemorySize;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06003BA5 RID: 15269 RVA: 0x000B47BD File Offset: 0x000B29BD
		public static string deviceUniqueIdentifier
		{
			get
			{
				return SystemInfo.deviceUniqueIdentifier;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06003BA6 RID: 15270 RVA: 0x000B47C4 File Offset: 0x000B29C4
		public static string deviceName
		{
			get
			{
				return SystemInfo.deviceName;
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06003BA7 RID: 15271 RVA: 0x000B47CB File Offset: 0x000B29CB
		public static string deviceModel
		{
			get
			{
				return SystemInfo.deviceModel;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06003BA8 RID: 15272 RVA: 0x000B47D2 File Offset: 0x000B29D2
		public static bool supportsAccelerometer
		{
			get
			{
				return SystemInfo.supportsAccelerometer;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06003BA9 RID: 15273 RVA: 0x000B47D9 File Offset: 0x000B29D9
		public static bool supportsGyroscope
		{
			get
			{
				return SystemInfo.supportsGyroscope;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06003BAA RID: 15274 RVA: 0x000B47E0 File Offset: 0x000B29E0
		public static bool supportsLocationService
		{
			get
			{
				return SystemInfo.supportsLocationService;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06003BAB RID: 15275 RVA: 0x000B47E7 File Offset: 0x000B29E7
		public static bool supportsVibration
		{
			get
			{
				return SystemInfo.supportsVibration;
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06003BAC RID: 15276 RVA: 0x000B47EE File Offset: 0x000B29EE
		public static bool supportsAudio
		{
			get
			{
				return SystemInfo.supportsAudio;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06003BAD RID: 15277 RVA: 0x000B47F5 File Offset: 0x000B29F5
		public static DeviceType deviceType
		{
			get
			{
				return SystemInfo.deviceType;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06003BAE RID: 15278 RVA: 0x000B47FC File Offset: 0x000B29FC
		public static int graphicsMemorySize
		{
			get
			{
				return SystemInfo.graphicsMemorySize;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06003BAF RID: 15279 RVA: 0x000B4803 File Offset: 0x000B2A03
		public static string graphicsDeviceName
		{
			get
			{
				return SystemInfo.graphicsDeviceName;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06003BB0 RID: 15280 RVA: 0x000B480A File Offset: 0x000B2A0A
		public static string graphicsDeviceVendor
		{
			get
			{
				return SystemInfo.graphicsDeviceVendor;
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06003BB1 RID: 15281 RVA: 0x000B4811 File Offset: 0x000B2A11
		public static int graphicsDeviceID
		{
			get
			{
				return SystemInfo.graphicsDeviceID;
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06003BB2 RID: 15282 RVA: 0x000B4818 File Offset: 0x000B2A18
		public static int graphicsDeviceVendorID
		{
			get
			{
				return SystemInfo.graphicsDeviceVendorID;
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06003BB3 RID: 15283 RVA: 0x000B481F File Offset: 0x000B2A1F
		public static UnityEngine.Rendering.GraphicsDeviceType graphicsDeviceType
		{
			get
			{
				return SystemInfo.graphicsDeviceType;
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06003BB4 RID: 15284 RVA: 0x000B4826 File Offset: 0x000B2A26
		public static bool graphicsUVStartsAtTop
		{
			get
			{
				return SystemInfo.graphicsUVStartsAtTop;
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06003BB5 RID: 15285 RVA: 0x000B482D File Offset: 0x000B2A2D
		public static string graphicsDeviceVersion
		{
			get
			{
				return SystemInfo.graphicsDeviceVersion;
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06003BB6 RID: 15286 RVA: 0x000B4834 File Offset: 0x000B2A34
		public static int graphicsShaderLevel
		{
			get
			{
				return SystemInfo.graphicsShaderLevel;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06003BB7 RID: 15287 RVA: 0x000B483B File Offset: 0x000B2A3B
		public static bool graphicsMultiThreaded
		{
			get
			{
				return SystemInfo.graphicsMultiThreaded;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06003BB8 RID: 15288 RVA: 0x000B4842 File Offset: 0x000B2A42
		public static UnityEngine.Rendering.RenderingThreadingMode renderingThreadingMode
		{
			get
			{
				return SystemInfo.renderingThreadingMode;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06003BB9 RID: 15289 RVA: 0x000B4849 File Offset: 0x000B2A49
		public static bool hasHiddenSurfaceRemovalOnGPU
		{
			get
			{
				return SystemInfo.hasHiddenSurfaceRemovalOnGPU;
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06003BBA RID: 15290 RVA: 0x000B4850 File Offset: 0x000B2A50
		public static bool hasDynamicUniformArrayIndexingInFragmentShaders
		{
			get
			{
				return SystemInfo.hasDynamicUniformArrayIndexingInFragmentShaders;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06003BBB RID: 15291 RVA: 0x000B4857 File Offset: 0x000B2A57
		public static bool supportsShadows
		{
			get
			{
				return SystemInfo.supportsShadows;
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06003BBC RID: 15292 RVA: 0x000B485E File Offset: 0x000B2A5E
		public static bool supportsRawShadowDepthSampling
		{
			get
			{
				return SystemInfo.supportsRawShadowDepthSampling;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06003BBD RID: 15293 RVA: 0x000B4865 File Offset: 0x000B2A65
		public static bool supportsMotionVectors
		{
			get
			{
				return SystemInfo.supportsMotionVectors;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06003BBE RID: 15294 RVA: 0x000B486C File Offset: 0x000B2A6C
		public static bool supports3DTextures
		{
			get
			{
				return SystemInfo.supports3DTextures;
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06003BBF RID: 15295 RVA: 0x000B4873 File Offset: 0x000B2A73
		public static bool supportsCompressed3DTextures
		{
			get
			{
				return SystemInfo.supportsCompressed3DTextures;
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06003BC0 RID: 15296 RVA: 0x000B487A File Offset: 0x000B2A7A
		public static bool supports2DArrayTextures
		{
			get
			{
				return SystemInfo.supports2DArrayTextures;
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06003BC1 RID: 15297 RVA: 0x000B4881 File Offset: 0x000B2A81
		public static bool supports3DRenderTextures
		{
			get
			{
				return SystemInfo.supports3DRenderTextures;
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06003BC2 RID: 15298 RVA: 0x000B4888 File Offset: 0x000B2A88
		public static bool supportsCubemapArrayTextures
		{
			get
			{
				return SystemInfo.supportsCubemapArrayTextures;
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06003BC3 RID: 15299 RVA: 0x000B488F File Offset: 0x000B2A8F
		public static bool supportsAnisotropicFilter
		{
			get
			{
				return SystemInfo.supportsAnisotropicFilter;
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06003BC4 RID: 15300 RVA: 0x000B4896 File Offset: 0x000B2A96
		public static UnityEngine.Rendering.CopyTextureSupport copyTextureSupport
		{
			get
			{
				return SystemInfo.copyTextureSupport;
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06003BC5 RID: 15301 RVA: 0x000B489D File Offset: 0x000B2A9D
		public static bool supportsComputeShaders
		{
			get
			{
				return SystemInfo.supportsComputeShaders;
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06003BC6 RID: 15302 RVA: 0x000B48A4 File Offset: 0x000B2AA4
		public static bool supportsGeometryShaders
		{
			get
			{
				return SystemInfo.supportsGeometryShaders;
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06003BC7 RID: 15303 RVA: 0x000B48AB File Offset: 0x000B2AAB
		public static bool supportsTessellationShaders
		{
			get
			{
				return SystemInfo.supportsTessellationShaders;
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06003BC8 RID: 15304 RVA: 0x000B48B2 File Offset: 0x000B2AB2
		public static bool supportsRenderTargetArrayIndexFromVertexShader
		{
			get
			{
				return SystemInfo.supportsRenderTargetArrayIndexFromVertexShader;
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06003BC9 RID: 15305 RVA: 0x000B48B9 File Offset: 0x000B2AB9
		public static bool supportsInstancing
		{
			get
			{
				return SystemInfo.supportsInstancing;
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06003BCA RID: 15306 RVA: 0x000B48C0 File Offset: 0x000B2AC0
		public static bool supportsHardwareQuadTopology
		{
			get
			{
				return SystemInfo.supportsHardwareQuadTopology;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06003BCB RID: 15307 RVA: 0x000B48C7 File Offset: 0x000B2AC7
		public static bool supports32bitsIndexBuffer
		{
			get
			{
				return SystemInfo.supports32bitsIndexBuffer;
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06003BCC RID: 15308 RVA: 0x000B48CE File Offset: 0x000B2ACE
		public static bool supportsSparseTextures
		{
			get
			{
				return SystemInfo.supportsSparseTextures;
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06003BCD RID: 15309 RVA: 0x000B48D5 File Offset: 0x000B2AD5
		public static int supportedRenderTargetCount
		{
			get
			{
				return SystemInfo.supportedRenderTargetCount;
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06003BCE RID: 15310 RVA: 0x000B48DC File Offset: 0x000B2ADC
		public static bool supportsSeparatedRenderTargetsBlend
		{
			get
			{
				return SystemInfo.supportsSeparatedRenderTargetsBlend;
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06003BCF RID: 15311 RVA: 0x000B48E3 File Offset: 0x000B2AE3
		public static int supportedRandomWriteTargetCount
		{
			get
			{
				return SystemInfo.supportedRandomWriteTargetCount;
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06003BD0 RID: 15312 RVA: 0x000B48EA File Offset: 0x000B2AEA
		public static int supportsMultisampledTextures
		{
			get
			{
				return SystemInfo.supportsMultisampledTextures;
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06003BD1 RID: 15313 RVA: 0x000B48F1 File Offset: 0x000B2AF1
		public static bool supportsMultisampled2DArrayTextures
		{
			get
			{
				return SystemInfo.supportsMultisampled2DArrayTextures;
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06003BD2 RID: 15314 RVA: 0x000B48F8 File Offset: 0x000B2AF8
		public static bool supportsMultisampleAutoResolve
		{
			get
			{
				return SystemInfo.supportsMultisampleAutoResolve;
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06003BD3 RID: 15315 RVA: 0x000B48FF File Offset: 0x000B2AFF
		public static int supportsTextureWrapMirrorOnce
		{
			get
			{
				return SystemInfo.supportsTextureWrapMirrorOnce;
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06003BD4 RID: 15316 RVA: 0x000B4906 File Offset: 0x000B2B06
		public static bool usesReversedZBuffer
		{
			get
			{
				return SystemInfo.usesReversedZBuffer;
			}
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x000B4910 File Offset: 0x000B2B10
		public static bool SupportsRenderTextureFormat(RenderTextureFormat format)
		{
			return SystemInfo.SupportsRenderTextureFormat(format);
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x000B4928 File Offset: 0x000B2B28
		public static bool SupportsBlendingOnRenderTextureFormat(RenderTextureFormat format)
		{
			return SystemInfo.SupportsBlendingOnRenderTextureFormat(format);
		}

		// Token: 0x06003BD7 RID: 15319 RVA: 0x000B4940 File Offset: 0x000B2B40
		public static bool SupportsTextureFormat(TextureFormat format)
		{
			return SystemInfo.SupportsTextureFormat(format);
		}

		// Token: 0x06003BD8 RID: 15320 RVA: 0x000B4958 File Offset: 0x000B2B58
		public static bool SupportsVertexAttributeFormat(UnityEngine.Rendering.VertexAttributeFormat format, int dimension)
		{
			return SystemInfo.SupportsVertexAttributeFormat(format, dimension);
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06003BD9 RID: 15321 RVA: 0x000B4971 File Offset: 0x000B2B71
		public static NPOTSupport npotSupport
		{
			get
			{
				return SystemInfo.npotSupport;
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06003BDA RID: 15322 RVA: 0x000B4978 File Offset: 0x000B2B78
		public static int maxTextureSize
		{
			get
			{
				return SystemInfo.maxTextureSize;
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06003BDB RID: 15323 RVA: 0x000B497F File Offset: 0x000B2B7F
		public static int maxTexture3DSize
		{
			get
			{
				return SystemInfo.maxTexture3DSize;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06003BDC RID: 15324 RVA: 0x000B4986 File Offset: 0x000B2B86
		public static int maxTextureArraySlices
		{
			get
			{
				return SystemInfo.maxTextureArraySlices;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06003BDD RID: 15325 RVA: 0x000B498D File Offset: 0x000B2B8D
		public static int maxCubemapSize
		{
			get
			{
				return SystemInfo.maxCubemapSize;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06003BDE RID: 15326 RVA: 0x000B4994 File Offset: 0x000B2B94
		public static int maxAnisotropyLevel
		{
			get
			{
				return SystemInfo.maxAnisotropyLevel;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06003BDF RID: 15327 RVA: 0x000B499B File Offset: 0x000B2B9B
		public static int maxComputeBufferInputsVertex
		{
			get
			{
				return SystemInfo.maxComputeBufferInputsVertex;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06003BE0 RID: 15328 RVA: 0x000B49A2 File Offset: 0x000B2BA2
		public static int maxComputeBufferInputsFragment
		{
			get
			{
				return SystemInfo.maxComputeBufferInputsFragment;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06003BE1 RID: 15329 RVA: 0x000B49A9 File Offset: 0x000B2BA9
		public static int maxComputeBufferInputsGeometry
		{
			get
			{
				return SystemInfo.maxComputeBufferInputsGeometry;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06003BE2 RID: 15330 RVA: 0x000B49B0 File Offset: 0x000B2BB0
		public static int maxComputeBufferInputsDomain
		{
			get
			{
				return SystemInfo.maxComputeBufferInputsDomain;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x000B49B7 File Offset: 0x000B2BB7
		public static int maxComputeBufferInputsHull
		{
			get
			{
				return SystemInfo.maxComputeBufferInputsHull;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06003BE4 RID: 15332 RVA: 0x000B49BE File Offset: 0x000B2BBE
		public static int maxComputeBufferInputsCompute
		{
			get
			{
				return SystemInfo.maxComputeBufferInputsCompute;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06003BE5 RID: 15333 RVA: 0x000B49C5 File Offset: 0x000B2BC5
		public static int maxComputeWorkGroupSize
		{
			get
			{
				return SystemInfo.maxComputeWorkGroupSize;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06003BE6 RID: 15334 RVA: 0x000B49CC File Offset: 0x000B2BCC
		public static int maxComputeWorkGroupSizeX
		{
			get
			{
				return SystemInfo.maxComputeWorkGroupSizeX;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06003BE7 RID: 15335 RVA: 0x000B49D3 File Offset: 0x000B2BD3
		public static int maxComputeWorkGroupSizeY
		{
			get
			{
				return SystemInfo.maxComputeWorkGroupSizeY;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06003BE8 RID: 15336 RVA: 0x000B49DA File Offset: 0x000B2BDA
		public static int maxComputeWorkGroupSizeZ
		{
			get
			{
				return SystemInfo.maxComputeWorkGroupSizeZ;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06003BE9 RID: 15337 RVA: 0x000B49E1 File Offset: 0x000B2BE1
		public static int computeSubGroupSize
		{
			get
			{
				return SystemInfo.computeSubGroupSize;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06003BEA RID: 15338 RVA: 0x000B49E8 File Offset: 0x000B2BE8
		public static bool supportsAsyncCompute
		{
			get
			{
				return SystemInfo.supportsAsyncCompute;
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06003BEB RID: 15339 RVA: 0x000B49EF File Offset: 0x000B2BEF
		public static bool supportsGpuRecorder
		{
			get
			{
				return SystemInfo.supportsGpuRecorder;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06003BEC RID: 15340 RVA: 0x000B49F6 File Offset: 0x000B2BF6
		public static bool supportsGraphicsFence
		{
			get
			{
				return SystemInfo.supportsGraphicsFence;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06003BED RID: 15341 RVA: 0x000B49FD File Offset: 0x000B2BFD
		public static bool supportsAsyncGPUReadback
		{
			get
			{
				return SystemInfo.supportsAsyncGPUReadback;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06003BEE RID: 15342 RVA: 0x000B4A04 File Offset: 0x000B2C04
		public static bool supportsRayTracing
		{
			get
			{
				return SystemInfo.supportsRayTracing;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06003BEF RID: 15343 RVA: 0x000B4A0B File Offset: 0x000B2C0B
		public static bool supportsSetConstantBuffer
		{
			get
			{
				return SystemInfo.supportsSetConstantBuffer;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06003BF0 RID: 15344 RVA: 0x000B4A12 File Offset: 0x000B2C12
		public static int constantBufferOffsetAlignment
		{
			get
			{
				return SystemInfo.constantBufferOffsetAlignment;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06003BF1 RID: 15345 RVA: 0x000B4A19 File Offset: 0x000B2C19
		public static long maxGraphicsBufferSize
		{
			get
			{
				return SystemInfo.maxGraphicsBufferSize;
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06003BF2 RID: 15346 RVA: 0x000B4A20 File Offset: 0x000B2C20
		public static bool hasMipMaxLevel
		{
			get
			{
				return SystemInfo.hasMipMaxLevel;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06003BF3 RID: 15347 RVA: 0x000B4A27 File Offset: 0x000B2C27
		public static bool supportsMipStreaming
		{
			get
			{
				return SystemInfo.supportsMipStreaming;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06003BF4 RID: 15348 RVA: 0x000B4A2E File Offset: 0x000B2C2E
		public static bool usesLoadStoreActions
		{
			get
			{
				return SystemInfo.usesLoadStoreActions;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06003BF5 RID: 15349 RVA: 0x000B4A35 File Offset: 0x000B2C35
		public static HDRDisplaySupportFlags hdrDisplaySupportFlags
		{
			get
			{
				return SystemInfo.hdrDisplaySupportFlags;
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06003BF6 RID: 15350 RVA: 0x000B4A3C File Offset: 0x000B2C3C
		public static bool supportsConservativeRaster
		{
			get
			{
				return SystemInfo.supportsConservativeRaster;
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x000B4A43 File Offset: 0x000B2C43
		public static bool supportsMultiview
		{
			get
			{
				return SystemInfo.supportsMultiview;
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06003BF8 RID: 15352 RVA: 0x000B4A4A File Offset: 0x000B2C4A
		public static bool supportsStoreAndResolveAction
		{
			get
			{
				return SystemInfo.supportsStoreAndResolveAction;
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06003BF9 RID: 15353 RVA: 0x000B4A51 File Offset: 0x000B2C51
		public static bool supportsMultisampleResolveDepth
		{
			get
			{
				return SystemInfo.supportsMultisampleResolveDepth;
			}
		}

		// Token: 0x06003BFA RID: 15354 RVA: 0x000B4A58 File Offset: 0x000B2C58
		public static bool IsFormatSupported(UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.FormatUsage usage)
		{
			return SystemInfo.IsFormatSupported(format, usage);
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x000B4A74 File Offset: 0x000B2C74
		public static UnityEngine.Experimental.Rendering.GraphicsFormat GetCompatibleFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.FormatUsage usage)
		{
			return SystemInfo.GetCompatibleFormat(format, usage);
		}

		// Token: 0x06003BFC RID: 15356 RVA: 0x000B4A90 File Offset: 0x000B2C90
		public static UnityEngine.Experimental.Rendering.GraphicsFormat GetGraphicsFormat(UnityEngine.Experimental.Rendering.DefaultFormat format)
		{
			return SystemInfo.GetGraphicsFormat(format);
		}

		// Token: 0x06003BFD RID: 15357 RVA: 0x000B4AA8 File Offset: 0x000B2CA8
		public static int GetRenderTextureSupportedMSAASampleCount(RenderTextureDescriptor desc)
		{
			return SystemInfo.GetRenderTextureSupportedMSAASampleCount(desc);
		}

		// Token: 0x06003BFE RID: 15358 RVA: 0x000B4AC0 File Offset: 0x000B2CC0
		public static bool SupportsRandomWriteOnRenderTextureFormat(RenderTextureFormat format)
		{
			return SystemInfo.SupportsRandomWriteOnRenderTextureFormat(format);
		}
	}
}
