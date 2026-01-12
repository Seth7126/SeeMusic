using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Unity.Collections;

namespace UnityEngine
{
	// Token: 0x02000AE4 RID: 2788
	public sealed class LineRenderer : Renderer
	{
		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x060037DB RID: 14299 RVA: 0x000B0842 File Offset: 0x000AEA42
		// (set) Token: 0x060037DD RID: 14301 RVA: 0x000B0AB9 File Offset: 0x000AECB9
		public float startWidth
		{
			get
			{
				return LineRenderer.get_startWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_startWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x060037DE RID: 14302 RVA: 0x000B0ACF File Offset: 0x000AECCF
		// (set) Token: 0x060037DF RID: 14303 RVA: 0x000B0AE1 File Offset: 0x000AECE1
		public float endWidth
		{
			get
			{
				return LineRenderer.get_endWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_endWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x060037E0 RID: 14304 RVA: 0x000B0AF7 File Offset: 0x000AECF7
		// (set) Token: 0x060037E1 RID: 14305 RVA: 0x000B0B09 File Offset: 0x000AED09
		public float widthMultiplier
		{
			get
			{
				return LineRenderer.get_widthMultiplierDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_widthMultiplierDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x060037E2 RID: 14306 RVA: 0x000B0B1F File Offset: 0x000AED1F
		// (set) Token: 0x060037E3 RID: 14307 RVA: 0x000B0B31 File Offset: 0x000AED31
		public int numCornerVertices
		{
			get
			{
				return LineRenderer.get_numCornerVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_numCornerVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x060037E4 RID: 14308 RVA: 0x000B0B47 File Offset: 0x000AED47
		// (set) Token: 0x060037E5 RID: 14309 RVA: 0x000B0B59 File Offset: 0x000AED59
		public int numCapVertices
		{
			get
			{
				return LineRenderer.get_numCapVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_numCapVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x060037E6 RID: 14310 RVA: 0x000B0B6F File Offset: 0x000AED6F
		// (set) Token: 0x060037E7 RID: 14311 RVA: 0x000B0B81 File Offset: 0x000AED81
		public bool useWorldSpace
		{
			get
			{
				return LineRenderer.get_useWorldSpaceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_useWorldSpaceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x060037E8 RID: 14312 RVA: 0x000B0B97 File Offset: 0x000AED97
		// (set) Token: 0x060037E9 RID: 14313 RVA: 0x000B0BA9 File Offset: 0x000AEDA9
		public bool loop
		{
			get
			{
				return LineRenderer.get_loopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_loopDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x060037EA RID: 14314 RVA: 0x000B0BC0 File Offset: 0x000AEDC0
		// (set) Token: 0x060037EB RID: 14315 RVA: 0x000B0BD6 File Offset: 0x000AEDD6
		public Color startColor
		{
			get
			{
				Color color;
				this.get_startColor_Injected(out color);
				return color;
			}
			set
			{
				this.set_startColor_Injected(ref value);
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x060037EC RID: 14316 RVA: 0x000B0BE0 File Offset: 0x000AEDE0
		// (set) Token: 0x060037ED RID: 14317 RVA: 0x000B0BF6 File Offset: 0x000AEDF6
		public Color endColor
		{
			get
			{
				Color color;
				this.get_endColor_Injected(out color);
				return color;
			}
			set
			{
				this.set_endColor_Injected(ref value);
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x060037EE RID: 14318 RVA: 0x000B0C00 File Offset: 0x000AEE00
		// (set) Token: 0x060037EF RID: 14319 RVA: 0x000B0C12 File Offset: 0x000AEE12
		public int positionCount
		{
			get
			{
				return LineRenderer.get_positionCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_positionCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060037F0 RID: 14320 RVA: 0x000B0C28 File Offset: 0x000AEE28
		public void SetPosition(int index, Vector3 position)
		{
			this.SetPosition_Injected(index, ref position);
		}

		// Token: 0x060037F1 RID: 14321 RVA: 0x000B0C34 File Offset: 0x000AEE34
		public Vector3 GetPosition(int index)
		{
			Vector3 vector;
			this.GetPosition_Injected(index, out vector);
			return vector;
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060037F2 RID: 14322 RVA: 0x000B0C4B File Offset: 0x000AEE4B
		// (set) Token: 0x060037F3 RID: 14323 RVA: 0x000B0C5D File Offset: 0x000AEE5D
		public float shadowBias
		{
			get
			{
				return LineRenderer.get_shadowBiasDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_shadowBiasDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x060037F4 RID: 14324 RVA: 0x000B0C73 File Offset: 0x000AEE73
		// (set) Token: 0x060037F5 RID: 14325 RVA: 0x000B0C85 File Offset: 0x000AEE85
		public bool generateLightingData
		{
			get
			{
				return LineRenderer.get_generateLightingDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_generateLightingDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060037F6 RID: 14326 RVA: 0x000B0C9B File Offset: 0x000AEE9B
		// (set) Token: 0x060037F7 RID: 14327 RVA: 0x000B0CAD File Offset: 0x000AEEAD
		public LineTextureMode textureMode
		{
			get
			{
				return LineRenderer.get_textureModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_textureModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060037F8 RID: 14328 RVA: 0x000B0CC3 File Offset: 0x000AEEC3
		// (set) Token: 0x060037F9 RID: 14329 RVA: 0x000B0CD5 File Offset: 0x000AEED5
		public LineAlignment alignment
		{
			get
			{
				return LineRenderer.get_alignmentDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LineRenderer.set_alignmentDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x060037FA RID: 14330 RVA: 0x000B0CEB File Offset: 0x000AEEEB
		public void Simplify(float tolerance)
		{
			LineRenderer.SimplifyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), tolerance);
		}

		// Token: 0x060037FB RID: 14331 RVA: 0x000B0D01 File Offset: 0x000AEF01
		public void BakeMesh(Mesh mesh, [Optional] bool useTransform)
		{
			this.BakeMesh(mesh, Camera.main, useTransform);
		}

		// Token: 0x060037FC RID: 14332 RVA: 0x000B0D12 File Offset: 0x000AEF12
		public void BakeMesh(Mesh mesh, Camera camera, [Optional] bool useTransform)
		{
			LineRenderer.BakeMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(mesh), IL2CPP.Il2CppObjectBaseToPtr(camera), useTransform);
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060037FD RID: 14333 RVA: 0x000B0D3C File Offset: 0x000AEF3C
		// (set) Token: 0x060037FE RID: 14334 RVA: 0x000B0D54 File Offset: 0x000AEF54
		public AnimationCurve widthCurve
		{
			get
			{
				return this.GetWidthCurveCopy();
			}
			set
			{
				this.SetWidthCurve(value);
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060037FF RID: 14335 RVA: 0x000B0D60 File Offset: 0x000AEF60
		// (set) Token: 0x06003800 RID: 14336 RVA: 0x000B0D78 File Offset: 0x000AEF78
		public Gradient colorGradient
		{
			get
			{
				return this.GetColorGradientCopy();
			}
			set
			{
				this.SetColorGradient(value);
			}
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x000B0D84 File Offset: 0x000AEF84
		public AnimationCurve GetWidthCurveCopy()
		{
			IntPtr intPtr = LineRenderer.GetWidthCurveCopyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x000B0DB9 File Offset: 0x000AEFB9
		public void SetWidthCurve(AnimationCurve curve)
		{
			LineRenderer.SetWidthCurveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(curve));
		}

		// Token: 0x06003803 RID: 14339 RVA: 0x000B0DD4 File Offset: 0x000AEFD4
		public Gradient GetColorGradientCopy()
		{
			IntPtr intPtr = LineRenderer.GetColorGradientCopyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gradient>(intPtr2) : null;
		}

		// Token: 0x06003804 RID: 14340 RVA: 0x000B0E09 File Offset: 0x000AF009
		public void SetColorGradient(Gradient curve)
		{
			LineRenderer.SetColorGradientDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(curve));
		}

		// Token: 0x06003805 RID: 14341 RVA: 0x000B0E24 File Offset: 0x000AF024
		public int GetPositions([Out] Il2CppStructArray<Vector3> positions)
		{
			return LineRenderer.GetPositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(positions));
		}

		// Token: 0x06003806 RID: 14342 RVA: 0x000B0E3F File Offset: 0x000AF03F
		public void SetPositions(Il2CppStructArray<Vector3> positions)
		{
			LineRenderer.SetPositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(positions));
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetPositions(Unity.Collections.NativeArray<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetPositions(Unity.Collections.NativeSlice<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x0000386C File Offset: 0x00001A6C
		public int GetPositions([Out] Unity.Collections.NativeArray<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x0000386C File Offset: 0x00001A6C
		public int GetPositions([Out] Unity.Collections.NativeSlice<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x000B0E5A File Offset: 0x000AF05A
		public void SetPositionsWithNativeContainer(IntPtr positions, int count)
		{
			LineRenderer.SetPositionsWithNativeContainerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), positions, count);
		}

		// Token: 0x0600380C RID: 14348 RVA: 0x000B0E74 File Offset: 0x000AF074
		public int GetPositionsWithNativeContainer(IntPtr positions, int length)
		{
			return LineRenderer.GetPositionsWithNativeContainerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), positions, length);
		}

		// Token: 0x0600380D RID: 14349 RVA: 0x000B0E8E File Offset: 0x000AF08E
		public void SetWidth(float start, float end)
		{
			this.startWidth = start;
			this.endWidth = end;
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x000B0EA1 File Offset: 0x000AF0A1
		public void SetColors(Color start, Color end)
		{
			this.startColor = start;
			this.endColor = end;
		}

		// Token: 0x0600380F RID: 14351 RVA: 0x000B0EB4 File Offset: 0x000AF0B4
		public void SetVertexCount(int count)
		{
			this.positionCount = count;
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06003810 RID: 14352 RVA: 0x000B0EC0 File Offset: 0x000AF0C0
		// (set) Token: 0x06003811 RID: 14353 RVA: 0x000B0EB4 File Offset: 0x000AF0B4
		public int numPositions
		{
			get
			{
				return this.positionCount;
			}
			set
			{
				this.positionCount = value;
			}
		}

		// Token: 0x06003812 RID: 14354 RVA: 0x000B0ED8 File Offset: 0x000AF0D8
		public void get_startColor_Injected(out Color ret)
		{
			LineRenderer.get_startColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06003813 RID: 14355 RVA: 0x000B0EEE File Offset: 0x000AF0EE
		public void set_startColor_Injected(ref Color value)
		{
			LineRenderer.set_startColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06003814 RID: 14356 RVA: 0x000B0F04 File Offset: 0x000AF104
		public void get_endColor_Injected(out Color ret)
		{
			LineRenderer.get_endColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06003815 RID: 14357 RVA: 0x000B0F1A File Offset: 0x000AF11A
		public void set_endColor_Injected(ref Color value)
		{
			LineRenderer.set_endColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06003816 RID: 14358 RVA: 0x000B0F30 File Offset: 0x000AF130
		public void SetPosition_Injected(int index, ref Vector3 position)
		{
			LineRenderer.SetPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, ref position);
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x000B0F4A File Offset: 0x000AF14A
		public void GetPosition_Injected(int index, out Vector3 ret)
		{
			LineRenderer.GetPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, out ret);
		}

		// Token: 0x040024A8 RID: 9384
		private static readonly LineRenderer.get_startWidthDelegate get_startWidthDelegateField = IL2CPP.ResolveICall<LineRenderer.get_startWidthDelegate>("UnityEngine.LineRenderer::get_startWidth");

		// Token: 0x040024A9 RID: 9385
		private static readonly LineRenderer.set_startWidthDelegate set_startWidthDelegateField = IL2CPP.ResolveICall<LineRenderer.set_startWidthDelegate>("UnityEngine.LineRenderer::set_startWidth");

		// Token: 0x040024AA RID: 9386
		private static readonly LineRenderer.get_endWidthDelegate get_endWidthDelegateField = IL2CPP.ResolveICall<LineRenderer.get_endWidthDelegate>("UnityEngine.LineRenderer::get_endWidth");

		// Token: 0x040024AB RID: 9387
		private static readonly LineRenderer.set_endWidthDelegate set_endWidthDelegateField = IL2CPP.ResolveICall<LineRenderer.set_endWidthDelegate>("UnityEngine.LineRenderer::set_endWidth");

		// Token: 0x040024AC RID: 9388
		private static readonly LineRenderer.get_widthMultiplierDelegate get_widthMultiplierDelegateField = IL2CPP.ResolveICall<LineRenderer.get_widthMultiplierDelegate>("UnityEngine.LineRenderer::get_widthMultiplier");

		// Token: 0x040024AD RID: 9389
		private static readonly LineRenderer.set_widthMultiplierDelegate set_widthMultiplierDelegateField = IL2CPP.ResolveICall<LineRenderer.set_widthMultiplierDelegate>("UnityEngine.LineRenderer::set_widthMultiplier");

		// Token: 0x040024AE RID: 9390
		private static readonly LineRenderer.get_numCornerVerticesDelegate get_numCornerVerticesDelegateField = IL2CPP.ResolveICall<LineRenderer.get_numCornerVerticesDelegate>("UnityEngine.LineRenderer::get_numCornerVertices");

		// Token: 0x040024AF RID: 9391
		private static readonly LineRenderer.set_numCornerVerticesDelegate set_numCornerVerticesDelegateField = IL2CPP.ResolveICall<LineRenderer.set_numCornerVerticesDelegate>("UnityEngine.LineRenderer::set_numCornerVertices");

		// Token: 0x040024B0 RID: 9392
		private static readonly LineRenderer.get_numCapVerticesDelegate get_numCapVerticesDelegateField = IL2CPP.ResolveICall<LineRenderer.get_numCapVerticesDelegate>("UnityEngine.LineRenderer::get_numCapVertices");

		// Token: 0x040024B1 RID: 9393
		private static readonly LineRenderer.set_numCapVerticesDelegate set_numCapVerticesDelegateField = IL2CPP.ResolveICall<LineRenderer.set_numCapVerticesDelegate>("UnityEngine.LineRenderer::set_numCapVertices");

		// Token: 0x040024B2 RID: 9394
		private static readonly LineRenderer.get_useWorldSpaceDelegate get_useWorldSpaceDelegateField = IL2CPP.ResolveICall<LineRenderer.get_useWorldSpaceDelegate>("UnityEngine.LineRenderer::get_useWorldSpace");

		// Token: 0x040024B3 RID: 9395
		private static readonly LineRenderer.set_useWorldSpaceDelegate set_useWorldSpaceDelegateField = IL2CPP.ResolveICall<LineRenderer.set_useWorldSpaceDelegate>("UnityEngine.LineRenderer::set_useWorldSpace");

		// Token: 0x040024B4 RID: 9396
		private static readonly LineRenderer.get_loopDelegate get_loopDelegateField = IL2CPP.ResolveICall<LineRenderer.get_loopDelegate>("UnityEngine.LineRenderer::get_loop");

		// Token: 0x040024B5 RID: 9397
		private static readonly LineRenderer.set_loopDelegate set_loopDelegateField = IL2CPP.ResolveICall<LineRenderer.set_loopDelegate>("UnityEngine.LineRenderer::set_loop");

		// Token: 0x040024B6 RID: 9398
		private static readonly LineRenderer.get_positionCountDelegate get_positionCountDelegateField = IL2CPP.ResolveICall<LineRenderer.get_positionCountDelegate>("UnityEngine.LineRenderer::get_positionCount");

		// Token: 0x040024B7 RID: 9399
		private static readonly LineRenderer.set_positionCountDelegate set_positionCountDelegateField = IL2CPP.ResolveICall<LineRenderer.set_positionCountDelegate>("UnityEngine.LineRenderer::set_positionCount");

		// Token: 0x040024B8 RID: 9400
		private static readonly LineRenderer.get_shadowBiasDelegate get_shadowBiasDelegateField = IL2CPP.ResolveICall<LineRenderer.get_shadowBiasDelegate>("UnityEngine.LineRenderer::get_shadowBias");

		// Token: 0x040024B9 RID: 9401
		private static readonly LineRenderer.set_shadowBiasDelegate set_shadowBiasDelegateField = IL2CPP.ResolveICall<LineRenderer.set_shadowBiasDelegate>("UnityEngine.LineRenderer::set_shadowBias");

		// Token: 0x040024BA RID: 9402
		private static readonly LineRenderer.get_generateLightingDataDelegate get_generateLightingDataDelegateField = IL2CPP.ResolveICall<LineRenderer.get_generateLightingDataDelegate>("UnityEngine.LineRenderer::get_generateLightingData");

		// Token: 0x040024BB RID: 9403
		private static readonly LineRenderer.set_generateLightingDataDelegate set_generateLightingDataDelegateField = IL2CPP.ResolveICall<LineRenderer.set_generateLightingDataDelegate>("UnityEngine.LineRenderer::set_generateLightingData");

		// Token: 0x040024BC RID: 9404
		private static readonly LineRenderer.get_textureModeDelegate get_textureModeDelegateField = IL2CPP.ResolveICall<LineRenderer.get_textureModeDelegate>("UnityEngine.LineRenderer::get_textureMode");

		// Token: 0x040024BD RID: 9405
		private static readonly LineRenderer.set_textureModeDelegate set_textureModeDelegateField = IL2CPP.ResolveICall<LineRenderer.set_textureModeDelegate>("UnityEngine.LineRenderer::set_textureMode");

		// Token: 0x040024BE RID: 9406
		private static readonly LineRenderer.get_alignmentDelegate get_alignmentDelegateField = IL2CPP.ResolveICall<LineRenderer.get_alignmentDelegate>("UnityEngine.LineRenderer::get_alignment");

		// Token: 0x040024BF RID: 9407
		private static readonly LineRenderer.set_alignmentDelegate set_alignmentDelegateField = IL2CPP.ResolveICall<LineRenderer.set_alignmentDelegate>("UnityEngine.LineRenderer::set_alignment");

		// Token: 0x040024C0 RID: 9408
		private static readonly LineRenderer.SimplifyDelegate SimplifyDelegateField = IL2CPP.ResolveICall<LineRenderer.SimplifyDelegate>("UnityEngine.LineRenderer::Simplify");

		// Token: 0x040024C1 RID: 9409
		private static readonly LineRenderer.BakeMeshDelegate BakeMeshDelegateField = IL2CPP.ResolveICall<LineRenderer.BakeMeshDelegate>("UnityEngine.LineRenderer::BakeMesh");

		// Token: 0x040024C2 RID: 9410
		private static readonly LineRenderer.GetWidthCurveCopyDelegate GetWidthCurveCopyDelegateField = IL2CPP.ResolveICall<LineRenderer.GetWidthCurveCopyDelegate>("UnityEngine.LineRenderer::GetWidthCurveCopy");

		// Token: 0x040024C3 RID: 9411
		private static readonly LineRenderer.SetWidthCurveDelegate SetWidthCurveDelegateField = IL2CPP.ResolveICall<LineRenderer.SetWidthCurveDelegate>("UnityEngine.LineRenderer::SetWidthCurve");

		// Token: 0x040024C4 RID: 9412
		private static readonly LineRenderer.GetColorGradientCopyDelegate GetColorGradientCopyDelegateField = IL2CPP.ResolveICall<LineRenderer.GetColorGradientCopyDelegate>("UnityEngine.LineRenderer::GetColorGradientCopy");

		// Token: 0x040024C5 RID: 9413
		private static readonly LineRenderer.SetColorGradientDelegate SetColorGradientDelegateField = IL2CPP.ResolveICall<LineRenderer.SetColorGradientDelegate>("UnityEngine.LineRenderer::SetColorGradient");

		// Token: 0x040024C6 RID: 9414
		private static readonly LineRenderer.GetPositionsDelegate GetPositionsDelegateField = IL2CPP.ResolveICall<LineRenderer.GetPositionsDelegate>("UnityEngine.LineRenderer::GetPositions");

		// Token: 0x040024C7 RID: 9415
		private static readonly LineRenderer.SetPositionsDelegate SetPositionsDelegateField = IL2CPP.ResolveICall<LineRenderer.SetPositionsDelegate>("UnityEngine.LineRenderer::SetPositions");

		// Token: 0x040024C8 RID: 9416
		private static readonly LineRenderer.SetPositionsWithNativeContainerDelegate SetPositionsWithNativeContainerDelegateField = IL2CPP.ResolveICall<LineRenderer.SetPositionsWithNativeContainerDelegate>("UnityEngine.LineRenderer::SetPositionsWithNativeContainer");

		// Token: 0x040024C9 RID: 9417
		private static readonly LineRenderer.GetPositionsWithNativeContainerDelegate GetPositionsWithNativeContainerDelegateField = IL2CPP.ResolveICall<LineRenderer.GetPositionsWithNativeContainerDelegate>("UnityEngine.LineRenderer::GetPositionsWithNativeContainer");

		// Token: 0x040024CA RID: 9418
		private static readonly LineRenderer.get_startColor_InjectedDelegate get_startColor_InjectedDelegateField = IL2CPP.ResolveICall<LineRenderer.get_startColor_InjectedDelegate>("UnityEngine.LineRenderer::get_startColor_Injected");

		// Token: 0x040024CB RID: 9419
		private static readonly LineRenderer.set_startColor_InjectedDelegate set_startColor_InjectedDelegateField = IL2CPP.ResolveICall<LineRenderer.set_startColor_InjectedDelegate>("UnityEngine.LineRenderer::set_startColor_Injected");

		// Token: 0x040024CC RID: 9420
		private static readonly LineRenderer.get_endColor_InjectedDelegate get_endColor_InjectedDelegateField = IL2CPP.ResolveICall<LineRenderer.get_endColor_InjectedDelegate>("UnityEngine.LineRenderer::get_endColor_Injected");

		// Token: 0x040024CD RID: 9421
		private static readonly LineRenderer.set_endColor_InjectedDelegate set_endColor_InjectedDelegateField = IL2CPP.ResolveICall<LineRenderer.set_endColor_InjectedDelegate>("UnityEngine.LineRenderer::set_endColor_Injected");

		// Token: 0x040024CE RID: 9422
		private static readonly LineRenderer.SetPosition_InjectedDelegate SetPosition_InjectedDelegateField = IL2CPP.ResolveICall<LineRenderer.SetPosition_InjectedDelegate>("UnityEngine.LineRenderer::SetPosition_Injected");

		// Token: 0x040024CF RID: 9423
		private static readonly LineRenderer.GetPosition_InjectedDelegate GetPosition_InjectedDelegateField = IL2CPP.ResolveICall<LineRenderer.GetPosition_InjectedDelegate>("UnityEngine.LineRenderer::GetPosition_Injected");

		// Token: 0x02000AE5 RID: 2789
		// (Invoke) Token: 0x06003819 RID: 14361
		private delegate float get_startWidthDelegate(IntPtr @this);

		// Token: 0x02000AE6 RID: 2790
		// (Invoke) Token: 0x0600381B RID: 14363
		private delegate void set_startWidthDelegate(IntPtr @this, float value);

		// Token: 0x02000AE7 RID: 2791
		// (Invoke) Token: 0x0600381D RID: 14365
		private delegate float get_endWidthDelegate(IntPtr @this);

		// Token: 0x02000AE8 RID: 2792
		// (Invoke) Token: 0x0600381F RID: 14367
		private delegate void set_endWidthDelegate(IntPtr @this, float value);

		// Token: 0x02000AE9 RID: 2793
		// (Invoke) Token: 0x06003821 RID: 14369
		private delegate float get_widthMultiplierDelegate(IntPtr @this);

		// Token: 0x02000AEA RID: 2794
		// (Invoke) Token: 0x06003823 RID: 14371
		private delegate void set_widthMultiplierDelegate(IntPtr @this, float value);

		// Token: 0x02000AEB RID: 2795
		// (Invoke) Token: 0x06003825 RID: 14373
		private delegate int get_numCornerVerticesDelegate(IntPtr @this);

		// Token: 0x02000AEC RID: 2796
		// (Invoke) Token: 0x06003827 RID: 14375
		private delegate void set_numCornerVerticesDelegate(IntPtr @this, int value);

		// Token: 0x02000AED RID: 2797
		// (Invoke) Token: 0x06003829 RID: 14377
		private delegate int get_numCapVerticesDelegate(IntPtr @this);

		// Token: 0x02000AEE RID: 2798
		// (Invoke) Token: 0x0600382B RID: 14379
		private delegate void set_numCapVerticesDelegate(IntPtr @this, int value);

		// Token: 0x02000AEF RID: 2799
		// (Invoke) Token: 0x0600382D RID: 14381
		private delegate bool get_useWorldSpaceDelegate(IntPtr @this);

		// Token: 0x02000AF0 RID: 2800
		// (Invoke) Token: 0x0600382F RID: 14383
		private delegate void set_useWorldSpaceDelegate(IntPtr @this, bool value);

		// Token: 0x02000AF1 RID: 2801
		// (Invoke) Token: 0x06003831 RID: 14385
		private delegate bool get_loopDelegate(IntPtr @this);

		// Token: 0x02000AF2 RID: 2802
		// (Invoke) Token: 0x06003833 RID: 14387
		private delegate void set_loopDelegate(IntPtr @this, bool value);

		// Token: 0x02000AF3 RID: 2803
		// (Invoke) Token: 0x06003835 RID: 14389
		private delegate int get_positionCountDelegate(IntPtr @this);

		// Token: 0x02000AF4 RID: 2804
		// (Invoke) Token: 0x06003837 RID: 14391
		private delegate void set_positionCountDelegate(IntPtr @this, int value);

		// Token: 0x02000AF5 RID: 2805
		// (Invoke) Token: 0x06003839 RID: 14393
		private delegate float get_shadowBiasDelegate(IntPtr @this);

		// Token: 0x02000AF6 RID: 2806
		// (Invoke) Token: 0x0600383B RID: 14395
		private delegate void set_shadowBiasDelegate(IntPtr @this, float value);

		// Token: 0x02000AF7 RID: 2807
		// (Invoke) Token: 0x0600383D RID: 14397
		private delegate bool get_generateLightingDataDelegate(IntPtr @this);

		// Token: 0x02000AF8 RID: 2808
		// (Invoke) Token: 0x0600383F RID: 14399
		private delegate void set_generateLightingDataDelegate(IntPtr @this, bool value);

		// Token: 0x02000AF9 RID: 2809
		// (Invoke) Token: 0x06003841 RID: 14401
		private delegate LineTextureMode get_textureModeDelegate(IntPtr @this);

		// Token: 0x02000AFA RID: 2810
		// (Invoke) Token: 0x06003843 RID: 14403
		private delegate void set_textureModeDelegate(IntPtr @this, LineTextureMode value);

		// Token: 0x02000AFB RID: 2811
		// (Invoke) Token: 0x06003845 RID: 14405
		private delegate LineAlignment get_alignmentDelegate(IntPtr @this);

		// Token: 0x02000AFC RID: 2812
		// (Invoke) Token: 0x06003847 RID: 14407
		private delegate void set_alignmentDelegate(IntPtr @this, LineAlignment value);

		// Token: 0x02000AFD RID: 2813
		// (Invoke) Token: 0x06003849 RID: 14409
		private delegate void SimplifyDelegate(IntPtr @this, float tolerance);

		// Token: 0x02000AFE RID: 2814
		// (Invoke) Token: 0x0600384B RID: 14411
		private delegate void BakeMeshDelegate(IntPtr @this, IntPtr mesh, IntPtr camera, bool useTransform);

		// Token: 0x02000AFF RID: 2815
		// (Invoke) Token: 0x0600384D RID: 14413
		private delegate IntPtr GetWidthCurveCopyDelegate(IntPtr @this);

		// Token: 0x02000B00 RID: 2816
		// (Invoke) Token: 0x0600384F RID: 14415
		private delegate void SetWidthCurveDelegate(IntPtr @this, IntPtr curve);

		// Token: 0x02000B01 RID: 2817
		// (Invoke) Token: 0x06003851 RID: 14417
		private delegate IntPtr GetColorGradientCopyDelegate(IntPtr @this);

		// Token: 0x02000B02 RID: 2818
		// (Invoke) Token: 0x06003853 RID: 14419
		private delegate void SetColorGradientDelegate(IntPtr @this, IntPtr curve);

		// Token: 0x02000B03 RID: 2819
		// (Invoke) Token: 0x06003855 RID: 14421
		private delegate int GetPositionsDelegate(IntPtr @this, [Out] IntPtr positions);

		// Token: 0x02000B04 RID: 2820
		// (Invoke) Token: 0x06003857 RID: 14423
		private delegate void SetPositionsDelegate(IntPtr @this, IntPtr positions);

		// Token: 0x02000B05 RID: 2821
		// (Invoke) Token: 0x06003859 RID: 14425
		private delegate void SetPositionsWithNativeContainerDelegate(IntPtr @this, IntPtr positions, int count);

		// Token: 0x02000B06 RID: 2822
		// (Invoke) Token: 0x0600385B RID: 14427
		private delegate int GetPositionsWithNativeContainerDelegate(IntPtr @this, IntPtr positions, int length);

		// Token: 0x02000B07 RID: 2823
		// (Invoke) Token: 0x0600385D RID: 14429
		private delegate void get_startColor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000B08 RID: 2824
		// (Invoke) Token: 0x0600385F RID: 14431
		private delegate void set_startColor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000B09 RID: 2825
		// (Invoke) Token: 0x06003861 RID: 14433
		private delegate void get_endColor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000B0A RID: 2826
		// (Invoke) Token: 0x06003863 RID: 14435
		private delegate void set_endColor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000B0B RID: 2827
		// (Invoke) Token: 0x06003865 RID: 14437
		private delegate void SetPosition_InjectedDelegate(IntPtr @this, int index, IntPtr position);

		// Token: 0x02000B0C RID: 2828
		// (Invoke) Token: 0x06003867 RID: 14439
		private delegate void GetPosition_InjectedDelegate(IntPtr @this, int index, [Out] IntPtr ret);
	}
}
