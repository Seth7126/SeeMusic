using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200017A RID: 378
	public static class ShaderPropertyId : Object
	{
		// Token: 0x060015EF RID: 5615 RVA: 0x000614AC File Offset: 0x0005F6AC
		// Note: this type is marked as 'beforefieldinit'.
		static ShaderPropertyId()
		{
			Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShaderPropertyId");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr);
			ShaderPropertyId.NativeFieldInfoPtr_glossyEnvironmentColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "glossyEnvironmentColor");
			ShaderPropertyId.NativeFieldInfoPtr_subtractiveShadowColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "subtractiveShadowColor");
			ShaderPropertyId.NativeFieldInfoPtr_glossyEnvironmentCubeMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "glossyEnvironmentCubeMap");
			ShaderPropertyId.NativeFieldInfoPtr_glossyEnvironmentCubeMapHDR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "glossyEnvironmentCubeMapHDR");
			ShaderPropertyId.NativeFieldInfoPtr_ambientSkyColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "ambientSkyColor");
			ShaderPropertyId.NativeFieldInfoPtr_ambientEquatorColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "ambientEquatorColor");
			ShaderPropertyId.NativeFieldInfoPtr_ambientGroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "ambientGroundColor");
			ShaderPropertyId.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "time");
			ShaderPropertyId.NativeFieldInfoPtr_sinTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "sinTime");
			ShaderPropertyId.NativeFieldInfoPtr_cosTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "cosTime");
			ShaderPropertyId.NativeFieldInfoPtr_deltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "deltaTime");
			ShaderPropertyId.NativeFieldInfoPtr_timeParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "timeParameters");
			ShaderPropertyId.NativeFieldInfoPtr_scaledScreenParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "scaledScreenParams");
			ShaderPropertyId.NativeFieldInfoPtr_worldSpaceCameraPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "worldSpaceCameraPos");
			ShaderPropertyId.NativeFieldInfoPtr_screenParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "screenParams");
			ShaderPropertyId.NativeFieldInfoPtr_projectionParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "projectionParams");
			ShaderPropertyId.NativeFieldInfoPtr_zBufferParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "zBufferParams");
			ShaderPropertyId.NativeFieldInfoPtr_orthoParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "orthoParams");
			ShaderPropertyId.NativeFieldInfoPtr_globalMipBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "globalMipBias");
			ShaderPropertyId.NativeFieldInfoPtr_screenSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "screenSize");
			ShaderPropertyId.NativeFieldInfoPtr_viewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "viewMatrix");
			ShaderPropertyId.NativeFieldInfoPtr_projectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "projectionMatrix");
			ShaderPropertyId.NativeFieldInfoPtr_viewAndProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "viewAndProjectionMatrix");
			ShaderPropertyId.NativeFieldInfoPtr_inverseViewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "inverseViewMatrix");
			ShaderPropertyId.NativeFieldInfoPtr_inverseProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "inverseProjectionMatrix");
			ShaderPropertyId.NativeFieldInfoPtr_inverseViewAndProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "inverseViewAndProjectionMatrix");
			ShaderPropertyId.NativeFieldInfoPtr_cameraProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "cameraProjectionMatrix");
			ShaderPropertyId.NativeFieldInfoPtr_inverseCameraProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "inverseCameraProjectionMatrix");
			ShaderPropertyId.NativeFieldInfoPtr_worldToCameraMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "worldToCameraMatrix");
			ShaderPropertyId.NativeFieldInfoPtr_cameraToWorldMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "cameraToWorldMatrix");
			ShaderPropertyId.NativeFieldInfoPtr_cameraWorldClipPlanes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "cameraWorldClipPlanes");
			ShaderPropertyId.NativeFieldInfoPtr_billboardNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "billboardNormal");
			ShaderPropertyId.NativeFieldInfoPtr_billboardTangent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "billboardTangent");
			ShaderPropertyId.NativeFieldInfoPtr_billboardCameraParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "billboardCameraParams");
			ShaderPropertyId.NativeFieldInfoPtr_sourceTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "sourceTex");
			ShaderPropertyId.NativeFieldInfoPtr_scaleBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "scaleBias");
			ShaderPropertyId.NativeFieldInfoPtr_scaleBiasRt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "scaleBiasRt");
			ShaderPropertyId.NativeFieldInfoPtr_rendererColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShaderPropertyId>.NativeClassPtr, "rendererColor");
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ShaderPropertyId(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x000617D4 File Offset: 0x0005F9D4
		// (set) Token: 0x060015F2 RID: 5618 RVA: 0x000617F2 File Offset: 0x0005F9F2
		public unsafe static int glossyEnvironmentColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_glossyEnvironmentColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_glossyEnvironmentColor, (void*)(&value));
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x060015F3 RID: 5619 RVA: 0x00061804 File Offset: 0x0005FA04
		// (set) Token: 0x060015F4 RID: 5620 RVA: 0x00061822 File Offset: 0x0005FA22
		public unsafe static int subtractiveShadowColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_subtractiveShadowColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_subtractiveShadowColor, (void*)(&value));
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x060015F5 RID: 5621 RVA: 0x00061834 File Offset: 0x0005FA34
		// (set) Token: 0x060015F6 RID: 5622 RVA: 0x00061852 File Offset: 0x0005FA52
		public unsafe static int glossyEnvironmentCubeMap
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_glossyEnvironmentCubeMap, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_glossyEnvironmentCubeMap, (void*)(&value));
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060015F7 RID: 5623 RVA: 0x00061864 File Offset: 0x0005FA64
		// (set) Token: 0x060015F8 RID: 5624 RVA: 0x00061882 File Offset: 0x0005FA82
		public unsafe static int glossyEnvironmentCubeMapHDR
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_glossyEnvironmentCubeMapHDR, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_glossyEnvironmentCubeMapHDR, (void*)(&value));
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060015F9 RID: 5625 RVA: 0x00061894 File Offset: 0x0005FA94
		// (set) Token: 0x060015FA RID: 5626 RVA: 0x000618B2 File Offset: 0x0005FAB2
		public unsafe static int ambientSkyColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_ambientSkyColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_ambientSkyColor, (void*)(&value));
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060015FB RID: 5627 RVA: 0x000618C4 File Offset: 0x0005FAC4
		// (set) Token: 0x060015FC RID: 5628 RVA: 0x000618E2 File Offset: 0x0005FAE2
		public unsafe static int ambientEquatorColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_ambientEquatorColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_ambientEquatorColor, (void*)(&value));
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060015FD RID: 5629 RVA: 0x000618F4 File Offset: 0x0005FAF4
		// (set) Token: 0x060015FE RID: 5630 RVA: 0x00061912 File Offset: 0x0005FB12
		public unsafe static int ambientGroundColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_ambientGroundColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_ambientGroundColor, (void*)(&value));
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x00061924 File Offset: 0x0005FB24
		// (set) Token: 0x06001600 RID: 5632 RVA: 0x00061942 File Offset: 0x0005FB42
		public unsafe static int time
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_time, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_time, (void*)(&value));
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x00061954 File Offset: 0x0005FB54
		// (set) Token: 0x06001602 RID: 5634 RVA: 0x00061972 File Offset: 0x0005FB72
		public unsafe static int sinTime
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_sinTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_sinTime, (void*)(&value));
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001603 RID: 5635 RVA: 0x00061984 File Offset: 0x0005FB84
		// (set) Token: 0x06001604 RID: 5636 RVA: 0x000619A2 File Offset: 0x0005FBA2
		public unsafe static int cosTime
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_cosTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_cosTime, (void*)(&value));
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x000619B4 File Offset: 0x0005FBB4
		// (set) Token: 0x06001606 RID: 5638 RVA: 0x000619D2 File Offset: 0x0005FBD2
		public unsafe static int deltaTime
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_deltaTime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_deltaTime, (void*)(&value));
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x000619E4 File Offset: 0x0005FBE4
		// (set) Token: 0x06001608 RID: 5640 RVA: 0x00061A02 File Offset: 0x0005FC02
		public unsafe static int timeParameters
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_timeParameters, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_timeParameters, (void*)(&value));
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x00061A14 File Offset: 0x0005FC14
		// (set) Token: 0x0600160A RID: 5642 RVA: 0x00061A32 File Offset: 0x0005FC32
		public unsafe static int scaledScreenParams
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_scaledScreenParams, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_scaledScreenParams, (void*)(&value));
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x00061A44 File Offset: 0x0005FC44
		// (set) Token: 0x0600160C RID: 5644 RVA: 0x00061A62 File Offset: 0x0005FC62
		public unsafe static int worldSpaceCameraPos
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_worldSpaceCameraPos, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_worldSpaceCameraPos, (void*)(&value));
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x00061A74 File Offset: 0x0005FC74
		// (set) Token: 0x0600160E RID: 5646 RVA: 0x00061A92 File Offset: 0x0005FC92
		public unsafe static int screenParams
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_screenParams, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_screenParams, (void*)(&value));
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x00061AA4 File Offset: 0x0005FCA4
		// (set) Token: 0x06001610 RID: 5648 RVA: 0x00061AC2 File Offset: 0x0005FCC2
		public unsafe static int projectionParams
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_projectionParams, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_projectionParams, (void*)(&value));
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x00061AD4 File Offset: 0x0005FCD4
		// (set) Token: 0x06001612 RID: 5650 RVA: 0x00061AF2 File Offset: 0x0005FCF2
		public unsafe static int zBufferParams
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_zBufferParams, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_zBufferParams, (void*)(&value));
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001613 RID: 5651 RVA: 0x00061B04 File Offset: 0x0005FD04
		// (set) Token: 0x06001614 RID: 5652 RVA: 0x00061B22 File Offset: 0x0005FD22
		public unsafe static int orthoParams
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_orthoParams, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_orthoParams, (void*)(&value));
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x00061B34 File Offset: 0x0005FD34
		// (set) Token: 0x06001616 RID: 5654 RVA: 0x00061B52 File Offset: 0x0005FD52
		public unsafe static int globalMipBias
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_globalMipBias, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_globalMipBias, (void*)(&value));
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x00061B64 File Offset: 0x0005FD64
		// (set) Token: 0x06001618 RID: 5656 RVA: 0x00061B82 File Offset: 0x0005FD82
		public unsafe static int screenSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_screenSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_screenSize, (void*)(&value));
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001619 RID: 5657 RVA: 0x00061B94 File Offset: 0x0005FD94
		// (set) Token: 0x0600161A RID: 5658 RVA: 0x00061BB2 File Offset: 0x0005FDB2
		public unsafe static int viewMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_viewMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_viewMatrix, (void*)(&value));
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x0600161B RID: 5659 RVA: 0x00061BC4 File Offset: 0x0005FDC4
		// (set) Token: 0x0600161C RID: 5660 RVA: 0x00061BE2 File Offset: 0x0005FDE2
		public unsafe static int projectionMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_projectionMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_projectionMatrix, (void*)(&value));
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x0600161D RID: 5661 RVA: 0x00061BF4 File Offset: 0x0005FDF4
		// (set) Token: 0x0600161E RID: 5662 RVA: 0x00061C12 File Offset: 0x0005FE12
		public unsafe static int viewAndProjectionMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_viewAndProjectionMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_viewAndProjectionMatrix, (void*)(&value));
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x00061C24 File Offset: 0x0005FE24
		// (set) Token: 0x06001620 RID: 5664 RVA: 0x00061C42 File Offset: 0x0005FE42
		public unsafe static int inverseViewMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_inverseViewMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_inverseViewMatrix, (void*)(&value));
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06001621 RID: 5665 RVA: 0x00061C54 File Offset: 0x0005FE54
		// (set) Token: 0x06001622 RID: 5666 RVA: 0x00061C72 File Offset: 0x0005FE72
		public unsafe static int inverseProjectionMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_inverseProjectionMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_inverseProjectionMatrix, (void*)(&value));
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06001623 RID: 5667 RVA: 0x00061C84 File Offset: 0x0005FE84
		// (set) Token: 0x06001624 RID: 5668 RVA: 0x00061CA2 File Offset: 0x0005FEA2
		public unsafe static int inverseViewAndProjectionMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_inverseViewAndProjectionMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_inverseViewAndProjectionMatrix, (void*)(&value));
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06001625 RID: 5669 RVA: 0x00061CB4 File Offset: 0x0005FEB4
		// (set) Token: 0x06001626 RID: 5670 RVA: 0x00061CD2 File Offset: 0x0005FED2
		public unsafe static int cameraProjectionMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_cameraProjectionMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_cameraProjectionMatrix, (void*)(&value));
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06001627 RID: 5671 RVA: 0x00061CE4 File Offset: 0x0005FEE4
		// (set) Token: 0x06001628 RID: 5672 RVA: 0x00061D02 File Offset: 0x0005FF02
		public unsafe static int inverseCameraProjectionMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_inverseCameraProjectionMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_inverseCameraProjectionMatrix, (void*)(&value));
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06001629 RID: 5673 RVA: 0x00061D14 File Offset: 0x0005FF14
		// (set) Token: 0x0600162A RID: 5674 RVA: 0x00061D32 File Offset: 0x0005FF32
		public unsafe static int worldToCameraMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_worldToCameraMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_worldToCameraMatrix, (void*)(&value));
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x0600162B RID: 5675 RVA: 0x00061D44 File Offset: 0x0005FF44
		// (set) Token: 0x0600162C RID: 5676 RVA: 0x00061D62 File Offset: 0x0005FF62
		public unsafe static int cameraToWorldMatrix
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_cameraToWorldMatrix, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_cameraToWorldMatrix, (void*)(&value));
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x00061D74 File Offset: 0x0005FF74
		// (set) Token: 0x0600162E RID: 5678 RVA: 0x00061D92 File Offset: 0x0005FF92
		public unsafe static int cameraWorldClipPlanes
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_cameraWorldClipPlanes, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_cameraWorldClipPlanes, (void*)(&value));
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x00061DA4 File Offset: 0x0005FFA4
		// (set) Token: 0x06001630 RID: 5680 RVA: 0x00061DC2 File Offset: 0x0005FFC2
		public unsafe static int billboardNormal
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_billboardNormal, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_billboardNormal, (void*)(&value));
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001631 RID: 5681 RVA: 0x00061DD4 File Offset: 0x0005FFD4
		// (set) Token: 0x06001632 RID: 5682 RVA: 0x00061DF2 File Offset: 0x0005FFF2
		public unsafe static int billboardTangent
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_billboardTangent, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_billboardTangent, (void*)(&value));
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x00061E04 File Offset: 0x00060004
		// (set) Token: 0x06001634 RID: 5684 RVA: 0x00061E22 File Offset: 0x00060022
		public unsafe static int billboardCameraParams
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_billboardCameraParams, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_billboardCameraParams, (void*)(&value));
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x00061E34 File Offset: 0x00060034
		// (set) Token: 0x06001636 RID: 5686 RVA: 0x00061E52 File Offset: 0x00060052
		public unsafe static int sourceTex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_sourceTex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_sourceTex, (void*)(&value));
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x00061E64 File Offset: 0x00060064
		// (set) Token: 0x06001638 RID: 5688 RVA: 0x00061E82 File Offset: 0x00060082
		public unsafe static int scaleBias
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_scaleBias, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_scaleBias, (void*)(&value));
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x00061E94 File Offset: 0x00060094
		// (set) Token: 0x0600163A RID: 5690 RVA: 0x00061EB2 File Offset: 0x000600B2
		public unsafe static int scaleBiasRt
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_scaleBiasRt, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_scaleBiasRt, (void*)(&value));
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x0600163B RID: 5691 RVA: 0x00061EC4 File Offset: 0x000600C4
		// (set) Token: 0x0600163C RID: 5692 RVA: 0x00061EE2 File Offset: 0x000600E2
		public unsafe static int rendererColor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShaderPropertyId.NativeFieldInfoPtr_rendererColor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShaderPropertyId.NativeFieldInfoPtr_rendererColor, (void*)(&value));
			}
		}

		// Token: 0x04000FC6 RID: 4038
		private static readonly IntPtr NativeFieldInfoPtr_glossyEnvironmentColor;

		// Token: 0x04000FC7 RID: 4039
		private static readonly IntPtr NativeFieldInfoPtr_subtractiveShadowColor;

		// Token: 0x04000FC8 RID: 4040
		private static readonly IntPtr NativeFieldInfoPtr_glossyEnvironmentCubeMap;

		// Token: 0x04000FC9 RID: 4041
		private static readonly IntPtr NativeFieldInfoPtr_glossyEnvironmentCubeMapHDR;

		// Token: 0x04000FCA RID: 4042
		private static readonly IntPtr NativeFieldInfoPtr_ambientSkyColor;

		// Token: 0x04000FCB RID: 4043
		private static readonly IntPtr NativeFieldInfoPtr_ambientEquatorColor;

		// Token: 0x04000FCC RID: 4044
		private static readonly IntPtr NativeFieldInfoPtr_ambientGroundColor;

		// Token: 0x04000FCD RID: 4045
		private static readonly IntPtr NativeFieldInfoPtr_time;

		// Token: 0x04000FCE RID: 4046
		private static readonly IntPtr NativeFieldInfoPtr_sinTime;

		// Token: 0x04000FCF RID: 4047
		private static readonly IntPtr NativeFieldInfoPtr_cosTime;

		// Token: 0x04000FD0 RID: 4048
		private static readonly IntPtr NativeFieldInfoPtr_deltaTime;

		// Token: 0x04000FD1 RID: 4049
		private static readonly IntPtr NativeFieldInfoPtr_timeParameters;

		// Token: 0x04000FD2 RID: 4050
		private static readonly IntPtr NativeFieldInfoPtr_scaledScreenParams;

		// Token: 0x04000FD3 RID: 4051
		private static readonly IntPtr NativeFieldInfoPtr_worldSpaceCameraPos;

		// Token: 0x04000FD4 RID: 4052
		private static readonly IntPtr NativeFieldInfoPtr_screenParams;

		// Token: 0x04000FD5 RID: 4053
		private static readonly IntPtr NativeFieldInfoPtr_projectionParams;

		// Token: 0x04000FD6 RID: 4054
		private static readonly IntPtr NativeFieldInfoPtr_zBufferParams;

		// Token: 0x04000FD7 RID: 4055
		private static readonly IntPtr NativeFieldInfoPtr_orthoParams;

		// Token: 0x04000FD8 RID: 4056
		private static readonly IntPtr NativeFieldInfoPtr_globalMipBias;

		// Token: 0x04000FD9 RID: 4057
		private static readonly IntPtr NativeFieldInfoPtr_screenSize;

		// Token: 0x04000FDA RID: 4058
		private static readonly IntPtr NativeFieldInfoPtr_viewMatrix;

		// Token: 0x04000FDB RID: 4059
		private static readonly IntPtr NativeFieldInfoPtr_projectionMatrix;

		// Token: 0x04000FDC RID: 4060
		private static readonly IntPtr NativeFieldInfoPtr_viewAndProjectionMatrix;

		// Token: 0x04000FDD RID: 4061
		private static readonly IntPtr NativeFieldInfoPtr_inverseViewMatrix;

		// Token: 0x04000FDE RID: 4062
		private static readonly IntPtr NativeFieldInfoPtr_inverseProjectionMatrix;

		// Token: 0x04000FDF RID: 4063
		private static readonly IntPtr NativeFieldInfoPtr_inverseViewAndProjectionMatrix;

		// Token: 0x04000FE0 RID: 4064
		private static readonly IntPtr NativeFieldInfoPtr_cameraProjectionMatrix;

		// Token: 0x04000FE1 RID: 4065
		private static readonly IntPtr NativeFieldInfoPtr_inverseCameraProjectionMatrix;

		// Token: 0x04000FE2 RID: 4066
		private static readonly IntPtr NativeFieldInfoPtr_worldToCameraMatrix;

		// Token: 0x04000FE3 RID: 4067
		private static readonly IntPtr NativeFieldInfoPtr_cameraToWorldMatrix;

		// Token: 0x04000FE4 RID: 4068
		private static readonly IntPtr NativeFieldInfoPtr_cameraWorldClipPlanes;

		// Token: 0x04000FE5 RID: 4069
		private static readonly IntPtr NativeFieldInfoPtr_billboardNormal;

		// Token: 0x04000FE6 RID: 4070
		private static readonly IntPtr NativeFieldInfoPtr_billboardTangent;

		// Token: 0x04000FE7 RID: 4071
		private static readonly IntPtr NativeFieldInfoPtr_billboardCameraParams;

		// Token: 0x04000FE8 RID: 4072
		private static readonly IntPtr NativeFieldInfoPtr_sourceTex;

		// Token: 0x04000FE9 RID: 4073
		private static readonly IntPtr NativeFieldInfoPtr_scaleBias;

		// Token: 0x04000FEA RID: 4074
		private static readonly IntPtr NativeFieldInfoPtr_scaleBiasRt;

		// Token: 0x04000FEB RID: 4075
		private static readonly IntPtr NativeFieldInfoPtr_rendererColor;
	}
}
