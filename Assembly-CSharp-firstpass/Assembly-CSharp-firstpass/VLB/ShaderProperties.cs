using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace VLB
{
	// Token: 0x02000029 RID: 41
	public static class ShaderProperties : Object
	{
		// Token: 0x06000204 RID: 516 RVA: 0x00009A34 File Offset: 0x00007C34
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderProperties()
		{
			Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "ShaderProperties");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr);
			ShaderProperties.NativeFieldInfoPtr_FadeOutFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "FadeOutFactor");
			ShaderProperties.NativeFieldInfoPtr_ClippingPlaneWS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "ClippingPlaneWS");
			ShaderProperties.NativeFieldInfoPtr_ClippingPlaneProps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "ClippingPlaneProps");
			ShaderProperties.NativeFieldInfoPtr_ConeSlopeCosSin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "ConeSlopeCosSin");
			ShaderProperties.NativeFieldInfoPtr_ConeRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "ConeRadius");
			ShaderProperties.NativeFieldInfoPtr_ConeApexOffsetZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "ConeApexOffsetZ");
			ShaderProperties.NativeFieldInfoPtr_ColorFlat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "ColorFlat");
			ShaderProperties.NativeFieldInfoPtr_AlphaInside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "AlphaInside");
			ShaderProperties.NativeFieldInfoPtr_AlphaOutside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "AlphaOutside");
			ShaderProperties.NativeFieldInfoPtr_AttenuationLerpLinearQuad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "AttenuationLerpLinearQuad");
			ShaderProperties.NativeFieldInfoPtr_DistanceFadeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "DistanceFadeStart");
			ShaderProperties.NativeFieldInfoPtr_DistanceFadeEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "DistanceFadeEnd");
			ShaderProperties.NativeFieldInfoPtr_DistanceCamClipping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "DistanceCamClipping");
			ShaderProperties.NativeFieldInfoPtr_FresnelPow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "FresnelPow");
			ShaderProperties.NativeFieldInfoPtr_GlareBehind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "GlareBehind");
			ShaderProperties.NativeFieldInfoPtr_GlareFrontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "GlareFrontal");
			ShaderProperties.NativeFieldInfoPtr_DrawCap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "DrawCap");
			ShaderProperties.NativeFieldInfoPtr_DepthBlendDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "DepthBlendDistance");
			ShaderProperties.NativeFieldInfoPtr_NoiseLocal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "NoiseLocal");
			ShaderProperties.NativeFieldInfoPtr_NoiseParam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "NoiseParam");
			ShaderProperties.NativeFieldInfoPtr_CameraParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "CameraParams");
			ShaderProperties.NativeFieldInfoPtr_CameraBufferSizeSRP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "CameraBufferSizeSRP");
			ShaderProperties.NativeFieldInfoPtr_ColorGradientMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "ColorGradientMatrix");
			ShaderProperties.NativeFieldInfoPtr_LocalToWorldMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "LocalToWorldMatrix");
			ShaderProperties.NativeFieldInfoPtr_WorldToLocalMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderProperties>.NativeClassPtr, "WorldToLocalMatrix");
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000027A0 File Offset: 0x000009A0
		public ShaderProperties(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00009C58 File Offset: 0x00007E58
		// (set) Token: 0x06000207 RID: 519 RVA: 0x00009C76 File Offset: 0x00007E76
		public unsafe static int FadeOutFactor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_FadeOutFactor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_FadeOutFactor, (void*)(&value));
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00009C88 File Offset: 0x00007E88
		// (set) Token: 0x06000209 RID: 521 RVA: 0x00009CA6 File Offset: 0x00007EA6
		public unsafe static int ClippingPlaneWS
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_ClippingPlaneWS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_ClippingPlaneWS, (void*)(&value));
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00009CB8 File Offset: 0x00007EB8
		// (set) Token: 0x0600020B RID: 523 RVA: 0x00009CD6 File Offset: 0x00007ED6
		public unsafe static int ClippingPlaneProps
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_ClippingPlaneProps, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_ClippingPlaneProps, (void*)(&value));
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00009CE8 File Offset: 0x00007EE8
		// (set) Token: 0x0600020D RID: 525 RVA: 0x00009D06 File Offset: 0x00007F06
		public unsafe static int ConeSlopeCosSin
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_ConeSlopeCosSin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_ConeSlopeCosSin, (void*)(&value));
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00009D18 File Offset: 0x00007F18
		// (set) Token: 0x0600020F RID: 527 RVA: 0x00009D36 File Offset: 0x00007F36
		public unsafe static int ConeRadius
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_ConeRadius, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_ConeRadius, (void*)(&value));
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00009D48 File Offset: 0x00007F48
		// (set) Token: 0x06000211 RID: 529 RVA: 0x00009D66 File Offset: 0x00007F66
		public unsafe static int ConeApexOffsetZ
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_ConeApexOffsetZ, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_ConeApexOffsetZ, (void*)(&value));
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00009D78 File Offset: 0x00007F78
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00009D96 File Offset: 0x00007F96
		public unsafe static int ColorFlat
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_ColorFlat, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_ColorFlat, (void*)(&value));
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00009DA8 File Offset: 0x00007FA8
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00009DC6 File Offset: 0x00007FC6
		public unsafe static int AlphaInside
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_AlphaInside, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_AlphaInside, (void*)(&value));
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00009DD8 File Offset: 0x00007FD8
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00009DF6 File Offset: 0x00007FF6
		public unsafe static int AlphaOutside
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_AlphaOutside, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_AlphaOutside, (void*)(&value));
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00009E08 File Offset: 0x00008008
		// (set) Token: 0x06000219 RID: 537 RVA: 0x00009E26 File Offset: 0x00008026
		public unsafe static int AttenuationLerpLinearQuad
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_AttenuationLerpLinearQuad, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_AttenuationLerpLinearQuad, (void*)(&value));
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00009E38 File Offset: 0x00008038
		// (set) Token: 0x0600021B RID: 539 RVA: 0x00009E56 File Offset: 0x00008056
		public unsafe static int DistanceFadeStart
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_DistanceFadeStart, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_DistanceFadeStart, (void*)(&value));
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00009E68 File Offset: 0x00008068
		// (set) Token: 0x0600021D RID: 541 RVA: 0x00009E86 File Offset: 0x00008086
		public unsafe static int DistanceFadeEnd
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_DistanceFadeEnd, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_DistanceFadeEnd, (void*)(&value));
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00009E98 File Offset: 0x00008098
		// (set) Token: 0x0600021F RID: 543 RVA: 0x00009EB6 File Offset: 0x000080B6
		public unsafe static int DistanceCamClipping
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_DistanceCamClipping, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_DistanceCamClipping, (void*)(&value));
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00009EC8 File Offset: 0x000080C8
		// (set) Token: 0x06000221 RID: 545 RVA: 0x00009EE6 File Offset: 0x000080E6
		public unsafe static int FresnelPow
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_FresnelPow, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_FresnelPow, (void*)(&value));
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00009EF8 File Offset: 0x000080F8
		// (set) Token: 0x06000223 RID: 547 RVA: 0x00009F16 File Offset: 0x00008116
		public unsafe static int GlareBehind
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_GlareBehind, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_GlareBehind, (void*)(&value));
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00009F28 File Offset: 0x00008128
		// (set) Token: 0x06000225 RID: 549 RVA: 0x00009F46 File Offset: 0x00008146
		public unsafe static int GlareFrontal
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_GlareFrontal, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_GlareFrontal, (void*)(&value));
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00009F58 File Offset: 0x00008158
		// (set) Token: 0x06000227 RID: 551 RVA: 0x00009F76 File Offset: 0x00008176
		public unsafe static int DrawCap
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_DrawCap, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_DrawCap, (void*)(&value));
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00009F88 File Offset: 0x00008188
		// (set) Token: 0x06000229 RID: 553 RVA: 0x00009FA6 File Offset: 0x000081A6
		public unsafe static int DepthBlendDistance
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_DepthBlendDistance, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_DepthBlendDistance, (void*)(&value));
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00009FB8 File Offset: 0x000081B8
		// (set) Token: 0x0600022B RID: 555 RVA: 0x00009FD6 File Offset: 0x000081D6
		public unsafe static int NoiseLocal
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_NoiseLocal, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_NoiseLocal, (void*)(&value));
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00009FE8 File Offset: 0x000081E8
		// (set) Token: 0x0600022D RID: 557 RVA: 0x0000A006 File Offset: 0x00008206
		public unsafe static int NoiseParam
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_NoiseParam, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_NoiseParam, (void*)(&value));
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000A018 File Offset: 0x00008218
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000A036 File Offset: 0x00008236
		public unsafe static int CameraParams
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_CameraParams, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_CameraParams, (void*)(&value));
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000A048 File Offset: 0x00008248
		// (set) Token: 0x06000231 RID: 561 RVA: 0x0000A066 File Offset: 0x00008266
		public unsafe static int CameraBufferSizeSRP
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_CameraBufferSizeSRP, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_CameraBufferSizeSRP, (void*)(&value));
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000A078 File Offset: 0x00008278
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000A096 File Offset: 0x00008296
		public unsafe static int ColorGradientMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_ColorGradientMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_ColorGradientMatrix, (void*)(&value));
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000A0A8 File Offset: 0x000082A8
		// (set) Token: 0x06000235 RID: 565 RVA: 0x0000A0C6 File Offset: 0x000082C6
		public unsafe static int LocalToWorldMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_LocalToWorldMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_LocalToWorldMatrix, (void*)(&value));
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000A0D8 File Offset: 0x000082D8
		// (set) Token: 0x06000237 RID: 567 RVA: 0x0000A0F6 File Offset: 0x000082F6
		public unsafe static int WorldToLocalMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderProperties.NativeFieldInfoPtr_WorldToLocalMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderProperties.NativeFieldInfoPtr_WorldToLocalMatrix, (void*)(&value));
			}
		}

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeFieldInfoPtr_FadeOutFactor;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeFieldInfoPtr_ClippingPlaneWS;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeFieldInfoPtr_ClippingPlaneProps;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeFieldInfoPtr_ConeSlopeCosSin;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeFieldInfoPtr_ConeRadius;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeFieldInfoPtr_ConeApexOffsetZ;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeFieldInfoPtr_ColorFlat;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeFieldInfoPtr_AlphaInside;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeFieldInfoPtr_AlphaOutside;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeFieldInfoPtr_AttenuationLerpLinearQuad;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeFieldInfoPtr_DistanceFadeStart;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeFieldInfoPtr_DistanceFadeEnd;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeFieldInfoPtr_DistanceCamClipping;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeFieldInfoPtr_FresnelPow;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeFieldInfoPtr_GlareBehind;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeFieldInfoPtr_GlareFrontal;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeFieldInfoPtr_DrawCap;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeFieldInfoPtr_DepthBlendDistance;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeFieldInfoPtr_NoiseLocal;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeFieldInfoPtr_NoiseParam;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeFieldInfoPtr_CameraParams;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeFieldInfoPtr_CameraBufferSizeSRP;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeFieldInfoPtr_ColorGradientMatrix;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeFieldInfoPtr_LocalToWorldMatrix;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeFieldInfoPtr_WorldToLocalMatrix;
	}
}
