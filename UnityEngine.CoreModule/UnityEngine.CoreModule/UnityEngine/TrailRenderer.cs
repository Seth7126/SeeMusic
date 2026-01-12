using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Unity.Collections;

namespace UnityEngine
{
	// Token: 0x02000AB3 RID: 2739
	public sealed class TrailRenderer : Renderer
	{
		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06003735 RID: 14133 RVA: 0x000B0014 File Offset: 0x000AE214
		// (set) Token: 0x06003737 RID: 14135 RVA: 0x000B0305 File Offset: 0x000AE505
		public float time
		{
			get
			{
				return TrailRenderer.get_timeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_timeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06003738 RID: 14136 RVA: 0x000B031B File Offset: 0x000AE51B
		// (set) Token: 0x06003739 RID: 14137 RVA: 0x000B032D File Offset: 0x000AE52D
		public float startWidth
		{
			get
			{
				return TrailRenderer.get_startWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_startWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x0600373A RID: 14138 RVA: 0x000B0343 File Offset: 0x000AE543
		// (set) Token: 0x0600373B RID: 14139 RVA: 0x000B0355 File Offset: 0x000AE555
		public float endWidth
		{
			get
			{
				return TrailRenderer.get_endWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_endWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x0600373C RID: 14140 RVA: 0x000B036B File Offset: 0x000AE56B
		// (set) Token: 0x0600373D RID: 14141 RVA: 0x000B037D File Offset: 0x000AE57D
		public float widthMultiplier
		{
			get
			{
				return TrailRenderer.get_widthMultiplierDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_widthMultiplierDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x0600373E RID: 14142 RVA: 0x000B0393 File Offset: 0x000AE593
		// (set) Token: 0x0600373F RID: 14143 RVA: 0x000B03A5 File Offset: 0x000AE5A5
		public bool autodestruct
		{
			get
			{
				return TrailRenderer.get_autodestructDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_autodestructDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06003740 RID: 14144 RVA: 0x000B03BB File Offset: 0x000AE5BB
		// (set) Token: 0x06003741 RID: 14145 RVA: 0x000B03CD File Offset: 0x000AE5CD
		public bool emitting
		{
			get
			{
				return TrailRenderer.get_emittingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_emittingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06003742 RID: 14146 RVA: 0x000B03E3 File Offset: 0x000AE5E3
		// (set) Token: 0x06003743 RID: 14147 RVA: 0x000B03F5 File Offset: 0x000AE5F5
		public int numCornerVertices
		{
			get
			{
				return TrailRenderer.get_numCornerVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_numCornerVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06003744 RID: 14148 RVA: 0x000B040B File Offset: 0x000AE60B
		// (set) Token: 0x06003745 RID: 14149 RVA: 0x000B041D File Offset: 0x000AE61D
		public int numCapVertices
		{
			get
			{
				return TrailRenderer.get_numCapVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_numCapVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06003746 RID: 14150 RVA: 0x000B0433 File Offset: 0x000AE633
		// (set) Token: 0x06003747 RID: 14151 RVA: 0x000B0445 File Offset: 0x000AE645
		public float minVertexDistance
		{
			get
			{
				return TrailRenderer.get_minVertexDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_minVertexDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06003748 RID: 14152 RVA: 0x000B045C File Offset: 0x000AE65C
		// (set) Token: 0x06003749 RID: 14153 RVA: 0x000B0472 File Offset: 0x000AE672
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

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x0600374A RID: 14154 RVA: 0x000B047C File Offset: 0x000AE67C
		// (set) Token: 0x0600374B RID: 14155 RVA: 0x000B0492 File Offset: 0x000AE692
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

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x0600374C RID: 14156 RVA: 0x000B049C File Offset: 0x000AE69C
		public int positionCount
		{
			get
			{
				return TrailRenderer.get_positionCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x000B04AE File Offset: 0x000AE6AE
		public void SetPosition(int index, Vector3 position)
		{
			this.SetPosition_Injected(index, ref position);
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x000B04BC File Offset: 0x000AE6BC
		public Vector3 GetPosition(int index)
		{
			Vector3 vector;
			this.GetPosition_Injected(index, out vector);
			return vector;
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x0600374F RID: 14159 RVA: 0x000B04D3 File Offset: 0x000AE6D3
		// (set) Token: 0x06003750 RID: 14160 RVA: 0x000B04E5 File Offset: 0x000AE6E5
		public float shadowBias
		{
			get
			{
				return TrailRenderer.get_shadowBiasDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_shadowBiasDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06003751 RID: 14161 RVA: 0x000B04FB File Offset: 0x000AE6FB
		// (set) Token: 0x06003752 RID: 14162 RVA: 0x000B050D File Offset: 0x000AE70D
		public bool generateLightingData
		{
			get
			{
				return TrailRenderer.get_generateLightingDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_generateLightingDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06003753 RID: 14163 RVA: 0x000B0523 File Offset: 0x000AE723
		// (set) Token: 0x06003754 RID: 14164 RVA: 0x000B0535 File Offset: 0x000AE735
		public LineTextureMode textureMode
		{
			get
			{
				return TrailRenderer.get_textureModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_textureModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06003755 RID: 14165 RVA: 0x000B054B File Offset: 0x000AE74B
		// (set) Token: 0x06003756 RID: 14166 RVA: 0x000B055D File Offset: 0x000AE75D
		public LineAlignment alignment
		{
			get
			{
				return TrailRenderer.get_alignmentDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TrailRenderer.set_alignmentDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x000B0573 File Offset: 0x000AE773
		public void Clear()
		{
			TrailRenderer.ClearDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x000B0585 File Offset: 0x000AE785
		public void BakeMesh(Mesh mesh, [Optional] bool useTransform)
		{
			this.BakeMesh(mesh, Camera.main, useTransform);
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x000B0596 File Offset: 0x000AE796
		public void BakeMesh(Mesh mesh, Camera camera, [Optional] bool useTransform)
		{
			TrailRenderer.BakeMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(mesh), IL2CPP.Il2CppObjectBaseToPtr(camera), useTransform);
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x0600375A RID: 14170 RVA: 0x000B05C0 File Offset: 0x000AE7C0
		// (set) Token: 0x0600375B RID: 14171 RVA: 0x000B05D8 File Offset: 0x000AE7D8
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

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x0600375C RID: 14172 RVA: 0x000B05E4 File Offset: 0x000AE7E4
		// (set) Token: 0x0600375D RID: 14173 RVA: 0x000B05FC File Offset: 0x000AE7FC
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

		// Token: 0x0600375E RID: 14174 RVA: 0x000B0608 File Offset: 0x000AE808
		public AnimationCurve GetWidthCurveCopy()
		{
			IntPtr intPtr = TrailRenderer.GetWidthCurveCopyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x000B063D File Offset: 0x000AE83D
		public void SetWidthCurve(AnimationCurve curve)
		{
			TrailRenderer.SetWidthCurveDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(curve));
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x000B0658 File Offset: 0x000AE858
		public Gradient GetColorGradientCopy()
		{
			IntPtr intPtr = TrailRenderer.GetColorGradientCopyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gradient>(intPtr2) : null;
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x000B068D File Offset: 0x000AE88D
		public void SetColorGradient(Gradient curve)
		{
			TrailRenderer.SetColorGradientDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(curve));
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x000B06A8 File Offset: 0x000AE8A8
		public int GetPositions([Out] Il2CppStructArray<Vector3> positions)
		{
			return TrailRenderer.GetPositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(positions));
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x000B06C3 File Offset: 0x000AE8C3
		public int GetVisiblePositions([Out] Il2CppStructArray<Vector3> positions)
		{
			return TrailRenderer.GetVisiblePositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(positions));
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x000B06DE File Offset: 0x000AE8DE
		public void SetPositions(Il2CppStructArray<Vector3> positions)
		{
			TrailRenderer.SetPositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(positions));
		}

		// Token: 0x06003765 RID: 14181 RVA: 0x000B06F9 File Offset: 0x000AE8F9
		public void AddPosition(Vector3 position)
		{
			this.AddPosition_Injected(ref position);
		}

		// Token: 0x06003766 RID: 14182 RVA: 0x000B0703 File Offset: 0x000AE903
		public void AddPositions(Il2CppStructArray<Vector3> positions)
		{
			TrailRenderer.AddPositionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(positions));
		}

		// Token: 0x06003767 RID: 14183 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetPositions(Unity.Collections.NativeArray<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetPositions(Unity.Collections.NativeSlice<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003769 RID: 14185 RVA: 0x0000386C File Offset: 0x00001A6C
		public int GetPositions([Out] Unity.Collections.NativeArray<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600376A RID: 14186 RVA: 0x0000386C File Offset: 0x00001A6C
		public int GetPositions([Out] Unity.Collections.NativeSlice<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600376B RID: 14187 RVA: 0x0000386C File Offset: 0x00001A6C
		public int GetVisiblePositions([Out] Unity.Collections.NativeArray<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x0000386C File Offset: 0x00001A6C
		public int GetVisiblePositions([Out] Unity.Collections.NativeSlice<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x0000386C File Offset: 0x00001A6C
		public void AddPositions([Out] Unity.Collections.NativeArray<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x0000386C File Offset: 0x00001A6C
		public void AddPositions([Out] Unity.Collections.NativeSlice<Vector3> positions)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600376F RID: 14191 RVA: 0x000B071E File Offset: 0x000AE91E
		public void SetPositionsWithNativeContainer(IntPtr positions, int count)
		{
			TrailRenderer.SetPositionsWithNativeContainerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), positions, count);
		}

		// Token: 0x06003770 RID: 14192 RVA: 0x000B0738 File Offset: 0x000AE938
		public int GetPositionsWithNativeContainer(IntPtr positions, int length)
		{
			return TrailRenderer.GetPositionsWithNativeContainerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), positions, length);
		}

		// Token: 0x06003771 RID: 14193 RVA: 0x000B0752 File Offset: 0x000AE952
		public int GetVisiblePositionsWithNativeContainer(IntPtr positions, int length)
		{
			return TrailRenderer.GetVisiblePositionsWithNativeContainerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), positions, length);
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x000B076C File Offset: 0x000AE96C
		public void AddPositionsWithNativeContainer(IntPtr positions, int length)
		{
			TrailRenderer.AddPositionsWithNativeContainerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), positions, length);
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06003773 RID: 14195 RVA: 0x000B0788 File Offset: 0x000AE988
		public int numPositions
		{
			get
			{
				return this.positionCount;
			}
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x000B07A0 File Offset: 0x000AE9A0
		public void get_startColor_Injected(out Color ret)
		{
			TrailRenderer.get_startColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x000B07B6 File Offset: 0x000AE9B6
		public void set_startColor_Injected(ref Color value)
		{
			TrailRenderer.set_startColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x000B07CC File Offset: 0x000AE9CC
		public void get_endColor_Injected(out Color ret)
		{
			TrailRenderer.get_endColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x000B07E2 File Offset: 0x000AE9E2
		public void set_endColor_Injected(ref Color value)
		{
			TrailRenderer.set_endColor_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x000B07F8 File Offset: 0x000AE9F8
		public void SetPosition_Injected(int index, ref Vector3 position)
		{
			TrailRenderer.SetPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, ref position);
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x000B0812 File Offset: 0x000AEA12
		public void GetPosition_Injected(int index, out Vector3 ret)
		{
			TrailRenderer.GetPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, out ret);
		}

		// Token: 0x0600377A RID: 14202 RVA: 0x000B082C File Offset: 0x000AEA2C
		public void AddPosition_Injected(ref Vector3 position)
		{
			TrailRenderer.AddPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position);
		}

		// Token: 0x04002478 RID: 9336
		private static readonly TrailRenderer.get_timeDelegate get_timeDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_timeDelegate>("UnityEngine.TrailRenderer::get_time");

		// Token: 0x04002479 RID: 9337
		private static readonly TrailRenderer.set_timeDelegate set_timeDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_timeDelegate>("UnityEngine.TrailRenderer::set_time");

		// Token: 0x0400247A RID: 9338
		private static readonly TrailRenderer.get_startWidthDelegate get_startWidthDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_startWidthDelegate>("UnityEngine.TrailRenderer::get_startWidth");

		// Token: 0x0400247B RID: 9339
		private static readonly TrailRenderer.set_startWidthDelegate set_startWidthDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_startWidthDelegate>("UnityEngine.TrailRenderer::set_startWidth");

		// Token: 0x0400247C RID: 9340
		private static readonly TrailRenderer.get_endWidthDelegate get_endWidthDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_endWidthDelegate>("UnityEngine.TrailRenderer::get_endWidth");

		// Token: 0x0400247D RID: 9341
		private static readonly TrailRenderer.set_endWidthDelegate set_endWidthDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_endWidthDelegate>("UnityEngine.TrailRenderer::set_endWidth");

		// Token: 0x0400247E RID: 9342
		private static readonly TrailRenderer.get_widthMultiplierDelegate get_widthMultiplierDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_widthMultiplierDelegate>("UnityEngine.TrailRenderer::get_widthMultiplier");

		// Token: 0x0400247F RID: 9343
		private static readonly TrailRenderer.set_widthMultiplierDelegate set_widthMultiplierDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_widthMultiplierDelegate>("UnityEngine.TrailRenderer::set_widthMultiplier");

		// Token: 0x04002480 RID: 9344
		private static readonly TrailRenderer.get_autodestructDelegate get_autodestructDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_autodestructDelegate>("UnityEngine.TrailRenderer::get_autodestruct");

		// Token: 0x04002481 RID: 9345
		private static readonly TrailRenderer.set_autodestructDelegate set_autodestructDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_autodestructDelegate>("UnityEngine.TrailRenderer::set_autodestruct");

		// Token: 0x04002482 RID: 9346
		private static readonly TrailRenderer.get_emittingDelegate get_emittingDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_emittingDelegate>("UnityEngine.TrailRenderer::get_emitting");

		// Token: 0x04002483 RID: 9347
		private static readonly TrailRenderer.set_emittingDelegate set_emittingDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_emittingDelegate>("UnityEngine.TrailRenderer::set_emitting");

		// Token: 0x04002484 RID: 9348
		private static readonly TrailRenderer.get_numCornerVerticesDelegate get_numCornerVerticesDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_numCornerVerticesDelegate>("UnityEngine.TrailRenderer::get_numCornerVertices");

		// Token: 0x04002485 RID: 9349
		private static readonly TrailRenderer.set_numCornerVerticesDelegate set_numCornerVerticesDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_numCornerVerticesDelegate>("UnityEngine.TrailRenderer::set_numCornerVertices");

		// Token: 0x04002486 RID: 9350
		private static readonly TrailRenderer.get_numCapVerticesDelegate get_numCapVerticesDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_numCapVerticesDelegate>("UnityEngine.TrailRenderer::get_numCapVertices");

		// Token: 0x04002487 RID: 9351
		private static readonly TrailRenderer.set_numCapVerticesDelegate set_numCapVerticesDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_numCapVerticesDelegate>("UnityEngine.TrailRenderer::set_numCapVertices");

		// Token: 0x04002488 RID: 9352
		private static readonly TrailRenderer.get_minVertexDistanceDelegate get_minVertexDistanceDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_minVertexDistanceDelegate>("UnityEngine.TrailRenderer::get_minVertexDistance");

		// Token: 0x04002489 RID: 9353
		private static readonly TrailRenderer.set_minVertexDistanceDelegate set_minVertexDistanceDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_minVertexDistanceDelegate>("UnityEngine.TrailRenderer::set_minVertexDistance");

		// Token: 0x0400248A RID: 9354
		private static readonly TrailRenderer.get_positionCountDelegate get_positionCountDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_positionCountDelegate>("UnityEngine.TrailRenderer::get_positionCount");

		// Token: 0x0400248B RID: 9355
		private static readonly TrailRenderer.get_shadowBiasDelegate get_shadowBiasDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_shadowBiasDelegate>("UnityEngine.TrailRenderer::get_shadowBias");

		// Token: 0x0400248C RID: 9356
		private static readonly TrailRenderer.set_shadowBiasDelegate set_shadowBiasDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_shadowBiasDelegate>("UnityEngine.TrailRenderer::set_shadowBias");

		// Token: 0x0400248D RID: 9357
		private static readonly TrailRenderer.get_generateLightingDataDelegate get_generateLightingDataDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_generateLightingDataDelegate>("UnityEngine.TrailRenderer::get_generateLightingData");

		// Token: 0x0400248E RID: 9358
		private static readonly TrailRenderer.set_generateLightingDataDelegate set_generateLightingDataDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_generateLightingDataDelegate>("UnityEngine.TrailRenderer::set_generateLightingData");

		// Token: 0x0400248F RID: 9359
		private static readonly TrailRenderer.get_textureModeDelegate get_textureModeDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_textureModeDelegate>("UnityEngine.TrailRenderer::get_textureMode");

		// Token: 0x04002490 RID: 9360
		private static readonly TrailRenderer.set_textureModeDelegate set_textureModeDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_textureModeDelegate>("UnityEngine.TrailRenderer::set_textureMode");

		// Token: 0x04002491 RID: 9361
		private static readonly TrailRenderer.get_alignmentDelegate get_alignmentDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_alignmentDelegate>("UnityEngine.TrailRenderer::get_alignment");

		// Token: 0x04002492 RID: 9362
		private static readonly TrailRenderer.set_alignmentDelegate set_alignmentDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_alignmentDelegate>("UnityEngine.TrailRenderer::set_alignment");

		// Token: 0x04002493 RID: 9363
		private static readonly TrailRenderer.ClearDelegate ClearDelegateField = IL2CPP.ResolveICall<TrailRenderer.ClearDelegate>("UnityEngine.TrailRenderer::Clear");

		// Token: 0x04002494 RID: 9364
		private static readonly TrailRenderer.BakeMeshDelegate BakeMeshDelegateField = IL2CPP.ResolveICall<TrailRenderer.BakeMeshDelegate>("UnityEngine.TrailRenderer::BakeMesh");

		// Token: 0x04002495 RID: 9365
		private static readonly TrailRenderer.GetWidthCurveCopyDelegate GetWidthCurveCopyDelegateField = IL2CPP.ResolveICall<TrailRenderer.GetWidthCurveCopyDelegate>("UnityEngine.TrailRenderer::GetWidthCurveCopy");

		// Token: 0x04002496 RID: 9366
		private static readonly TrailRenderer.SetWidthCurveDelegate SetWidthCurveDelegateField = IL2CPP.ResolveICall<TrailRenderer.SetWidthCurveDelegate>("UnityEngine.TrailRenderer::SetWidthCurve");

		// Token: 0x04002497 RID: 9367
		private static readonly TrailRenderer.GetColorGradientCopyDelegate GetColorGradientCopyDelegateField = IL2CPP.ResolveICall<TrailRenderer.GetColorGradientCopyDelegate>("UnityEngine.TrailRenderer::GetColorGradientCopy");

		// Token: 0x04002498 RID: 9368
		private static readonly TrailRenderer.SetColorGradientDelegate SetColorGradientDelegateField = IL2CPP.ResolveICall<TrailRenderer.SetColorGradientDelegate>("UnityEngine.TrailRenderer::SetColorGradient");

		// Token: 0x04002499 RID: 9369
		private static readonly TrailRenderer.GetPositionsDelegate GetPositionsDelegateField = IL2CPP.ResolveICall<TrailRenderer.GetPositionsDelegate>("UnityEngine.TrailRenderer::GetPositions");

		// Token: 0x0400249A RID: 9370
		private static readonly TrailRenderer.GetVisiblePositionsDelegate GetVisiblePositionsDelegateField = IL2CPP.ResolveICall<TrailRenderer.GetVisiblePositionsDelegate>("UnityEngine.TrailRenderer::GetVisiblePositions");

		// Token: 0x0400249B RID: 9371
		private static readonly TrailRenderer.SetPositionsDelegate SetPositionsDelegateField = IL2CPP.ResolveICall<TrailRenderer.SetPositionsDelegate>("UnityEngine.TrailRenderer::SetPositions");

		// Token: 0x0400249C RID: 9372
		private static readonly TrailRenderer.AddPositionsDelegate AddPositionsDelegateField = IL2CPP.ResolveICall<TrailRenderer.AddPositionsDelegate>("UnityEngine.TrailRenderer::AddPositions");

		// Token: 0x0400249D RID: 9373
		private static readonly TrailRenderer.SetPositionsWithNativeContainerDelegate SetPositionsWithNativeContainerDelegateField = IL2CPP.ResolveICall<TrailRenderer.SetPositionsWithNativeContainerDelegate>("UnityEngine.TrailRenderer::SetPositionsWithNativeContainer");

		// Token: 0x0400249E RID: 9374
		private static readonly TrailRenderer.GetPositionsWithNativeContainerDelegate GetPositionsWithNativeContainerDelegateField = IL2CPP.ResolveICall<TrailRenderer.GetPositionsWithNativeContainerDelegate>("UnityEngine.TrailRenderer::GetPositionsWithNativeContainer");

		// Token: 0x0400249F RID: 9375
		private static readonly TrailRenderer.GetVisiblePositionsWithNativeContainerDelegate GetVisiblePositionsWithNativeContainerDelegateField = IL2CPP.ResolveICall<TrailRenderer.GetVisiblePositionsWithNativeContainerDelegate>("UnityEngine.TrailRenderer::GetVisiblePositionsWithNativeContainer");

		// Token: 0x040024A0 RID: 9376
		private static readonly TrailRenderer.AddPositionsWithNativeContainerDelegate AddPositionsWithNativeContainerDelegateField = IL2CPP.ResolveICall<TrailRenderer.AddPositionsWithNativeContainerDelegate>("UnityEngine.TrailRenderer::AddPositionsWithNativeContainer");

		// Token: 0x040024A1 RID: 9377
		private static readonly TrailRenderer.get_startColor_InjectedDelegate get_startColor_InjectedDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_startColor_InjectedDelegate>("UnityEngine.TrailRenderer::get_startColor_Injected");

		// Token: 0x040024A2 RID: 9378
		private static readonly TrailRenderer.set_startColor_InjectedDelegate set_startColor_InjectedDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_startColor_InjectedDelegate>("UnityEngine.TrailRenderer::set_startColor_Injected");

		// Token: 0x040024A3 RID: 9379
		private static readonly TrailRenderer.get_endColor_InjectedDelegate get_endColor_InjectedDelegateField = IL2CPP.ResolveICall<TrailRenderer.get_endColor_InjectedDelegate>("UnityEngine.TrailRenderer::get_endColor_Injected");

		// Token: 0x040024A4 RID: 9380
		private static readonly TrailRenderer.set_endColor_InjectedDelegate set_endColor_InjectedDelegateField = IL2CPP.ResolveICall<TrailRenderer.set_endColor_InjectedDelegate>("UnityEngine.TrailRenderer::set_endColor_Injected");

		// Token: 0x040024A5 RID: 9381
		private static readonly TrailRenderer.SetPosition_InjectedDelegate SetPosition_InjectedDelegateField = IL2CPP.ResolveICall<TrailRenderer.SetPosition_InjectedDelegate>("UnityEngine.TrailRenderer::SetPosition_Injected");

		// Token: 0x040024A6 RID: 9382
		private static readonly TrailRenderer.GetPosition_InjectedDelegate GetPosition_InjectedDelegateField = IL2CPP.ResolveICall<TrailRenderer.GetPosition_InjectedDelegate>("UnityEngine.TrailRenderer::GetPosition_Injected");

		// Token: 0x040024A7 RID: 9383
		private static readonly TrailRenderer.AddPosition_InjectedDelegate AddPosition_InjectedDelegateField = IL2CPP.ResolveICall<TrailRenderer.AddPosition_InjectedDelegate>("UnityEngine.TrailRenderer::AddPosition_Injected");

		// Token: 0x02000AB4 RID: 2740
		// (Invoke) Token: 0x0600377C RID: 14204
		private delegate float get_timeDelegate(IntPtr @this);

		// Token: 0x02000AB5 RID: 2741
		// (Invoke) Token: 0x0600377E RID: 14206
		private delegate void set_timeDelegate(IntPtr @this, float value);

		// Token: 0x02000AB6 RID: 2742
		// (Invoke) Token: 0x06003780 RID: 14208
		private delegate float get_startWidthDelegate(IntPtr @this);

		// Token: 0x02000AB7 RID: 2743
		// (Invoke) Token: 0x06003782 RID: 14210
		private delegate void set_startWidthDelegate(IntPtr @this, float value);

		// Token: 0x02000AB8 RID: 2744
		// (Invoke) Token: 0x06003784 RID: 14212
		private delegate float get_endWidthDelegate(IntPtr @this);

		// Token: 0x02000AB9 RID: 2745
		// (Invoke) Token: 0x06003786 RID: 14214
		private delegate void set_endWidthDelegate(IntPtr @this, float value);

		// Token: 0x02000ABA RID: 2746
		// (Invoke) Token: 0x06003788 RID: 14216
		private delegate float get_widthMultiplierDelegate(IntPtr @this);

		// Token: 0x02000ABB RID: 2747
		// (Invoke) Token: 0x0600378A RID: 14218
		private delegate void set_widthMultiplierDelegate(IntPtr @this, float value);

		// Token: 0x02000ABC RID: 2748
		// (Invoke) Token: 0x0600378C RID: 14220
		private delegate bool get_autodestructDelegate(IntPtr @this);

		// Token: 0x02000ABD RID: 2749
		// (Invoke) Token: 0x0600378E RID: 14222
		private delegate void set_autodestructDelegate(IntPtr @this, bool value);

		// Token: 0x02000ABE RID: 2750
		// (Invoke) Token: 0x06003790 RID: 14224
		private delegate bool get_emittingDelegate(IntPtr @this);

		// Token: 0x02000ABF RID: 2751
		// (Invoke) Token: 0x06003792 RID: 14226
		private delegate void set_emittingDelegate(IntPtr @this, bool value);

		// Token: 0x02000AC0 RID: 2752
		// (Invoke) Token: 0x06003794 RID: 14228
		private delegate int get_numCornerVerticesDelegate(IntPtr @this);

		// Token: 0x02000AC1 RID: 2753
		// (Invoke) Token: 0x06003796 RID: 14230
		private delegate void set_numCornerVerticesDelegate(IntPtr @this, int value);

		// Token: 0x02000AC2 RID: 2754
		// (Invoke) Token: 0x06003798 RID: 14232
		private delegate int get_numCapVerticesDelegate(IntPtr @this);

		// Token: 0x02000AC3 RID: 2755
		// (Invoke) Token: 0x0600379A RID: 14234
		private delegate void set_numCapVerticesDelegate(IntPtr @this, int value);

		// Token: 0x02000AC4 RID: 2756
		// (Invoke) Token: 0x0600379C RID: 14236
		private delegate float get_minVertexDistanceDelegate(IntPtr @this);

		// Token: 0x02000AC5 RID: 2757
		// (Invoke) Token: 0x0600379E RID: 14238
		private delegate void set_minVertexDistanceDelegate(IntPtr @this, float value);

		// Token: 0x02000AC6 RID: 2758
		// (Invoke) Token: 0x060037A0 RID: 14240
		private delegate int get_positionCountDelegate(IntPtr @this);

		// Token: 0x02000AC7 RID: 2759
		// (Invoke) Token: 0x060037A2 RID: 14242
		private delegate float get_shadowBiasDelegate(IntPtr @this);

		// Token: 0x02000AC8 RID: 2760
		// (Invoke) Token: 0x060037A4 RID: 14244
		private delegate void set_shadowBiasDelegate(IntPtr @this, float value);

		// Token: 0x02000AC9 RID: 2761
		// (Invoke) Token: 0x060037A6 RID: 14246
		private delegate bool get_generateLightingDataDelegate(IntPtr @this);

		// Token: 0x02000ACA RID: 2762
		// (Invoke) Token: 0x060037A8 RID: 14248
		private delegate void set_generateLightingDataDelegate(IntPtr @this, bool value);

		// Token: 0x02000ACB RID: 2763
		// (Invoke) Token: 0x060037AA RID: 14250
		private delegate LineTextureMode get_textureModeDelegate(IntPtr @this);

		// Token: 0x02000ACC RID: 2764
		// (Invoke) Token: 0x060037AC RID: 14252
		private delegate void set_textureModeDelegate(IntPtr @this, LineTextureMode value);

		// Token: 0x02000ACD RID: 2765
		// (Invoke) Token: 0x060037AE RID: 14254
		private delegate LineAlignment get_alignmentDelegate(IntPtr @this);

		// Token: 0x02000ACE RID: 2766
		// (Invoke) Token: 0x060037B0 RID: 14256
		private delegate void set_alignmentDelegate(IntPtr @this, LineAlignment value);

		// Token: 0x02000ACF RID: 2767
		// (Invoke) Token: 0x060037B2 RID: 14258
		private delegate void ClearDelegate(IntPtr @this);

		// Token: 0x02000AD0 RID: 2768
		// (Invoke) Token: 0x060037B4 RID: 14260
		private delegate void BakeMeshDelegate(IntPtr @this, IntPtr mesh, IntPtr camera, bool useTransform);

		// Token: 0x02000AD1 RID: 2769
		// (Invoke) Token: 0x060037B6 RID: 14262
		private delegate IntPtr GetWidthCurveCopyDelegate(IntPtr @this);

		// Token: 0x02000AD2 RID: 2770
		// (Invoke) Token: 0x060037B8 RID: 14264
		private delegate void SetWidthCurveDelegate(IntPtr @this, IntPtr curve);

		// Token: 0x02000AD3 RID: 2771
		// (Invoke) Token: 0x060037BA RID: 14266
		private delegate IntPtr GetColorGradientCopyDelegate(IntPtr @this);

		// Token: 0x02000AD4 RID: 2772
		// (Invoke) Token: 0x060037BC RID: 14268
		private delegate void SetColorGradientDelegate(IntPtr @this, IntPtr curve);

		// Token: 0x02000AD5 RID: 2773
		// (Invoke) Token: 0x060037BE RID: 14270
		private delegate int GetPositionsDelegate(IntPtr @this, [Out] IntPtr positions);

		// Token: 0x02000AD6 RID: 2774
		// (Invoke) Token: 0x060037C0 RID: 14272
		private delegate int GetVisiblePositionsDelegate(IntPtr @this, [Out] IntPtr positions);

		// Token: 0x02000AD7 RID: 2775
		// (Invoke) Token: 0x060037C2 RID: 14274
		private delegate void SetPositionsDelegate(IntPtr @this, IntPtr positions);

		// Token: 0x02000AD8 RID: 2776
		// (Invoke) Token: 0x060037C4 RID: 14276
		private delegate void AddPositionsDelegate(IntPtr @this, IntPtr positions);

		// Token: 0x02000AD9 RID: 2777
		// (Invoke) Token: 0x060037C6 RID: 14278
		private delegate void SetPositionsWithNativeContainerDelegate(IntPtr @this, IntPtr positions, int count);

		// Token: 0x02000ADA RID: 2778
		// (Invoke) Token: 0x060037C8 RID: 14280
		private delegate int GetPositionsWithNativeContainerDelegate(IntPtr @this, IntPtr positions, int length);

		// Token: 0x02000ADB RID: 2779
		// (Invoke) Token: 0x060037CA RID: 14282
		private delegate int GetVisiblePositionsWithNativeContainerDelegate(IntPtr @this, IntPtr positions, int length);

		// Token: 0x02000ADC RID: 2780
		// (Invoke) Token: 0x060037CC RID: 14284
		private delegate void AddPositionsWithNativeContainerDelegate(IntPtr @this, IntPtr positions, int length);

		// Token: 0x02000ADD RID: 2781
		// (Invoke) Token: 0x060037CE RID: 14286
		private delegate void get_startColor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000ADE RID: 2782
		// (Invoke) Token: 0x060037D0 RID: 14288
		private delegate void set_startColor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000ADF RID: 2783
		// (Invoke) Token: 0x060037D2 RID: 14290
		private delegate void get_endColor_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000AE0 RID: 2784
		// (Invoke) Token: 0x060037D4 RID: 14292
		private delegate void set_endColor_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000AE1 RID: 2785
		// (Invoke) Token: 0x060037D6 RID: 14294
		private delegate void SetPosition_InjectedDelegate(IntPtr @this, int index, IntPtr position);

		// Token: 0x02000AE2 RID: 2786
		// (Invoke) Token: 0x060037D8 RID: 14296
		private delegate void GetPosition_InjectedDelegate(IntPtr @this, int index, [Out] IntPtr ret);

		// Token: 0x02000AE3 RID: 2787
		// (Invoke) Token: 0x060037DA RID: 14298
		private delegate void AddPosition_InjectedDelegate(IntPtr @this, IntPtr position);
	}
}
