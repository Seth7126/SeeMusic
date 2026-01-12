using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020003D8 RID: 984
	public class SkinnedMeshRenderer : Renderer
	{
		// Token: 0x06001248 RID: 4680 RVA: 0x000315E0 File Offset: 0x0002F7E0
		// Note: this type is marked as 'beforefieldinit'.
		static SkinnedMeshRenderer()
		{
			Il2CppClassPointerStore<SkinnedMeshRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "SkinnedMeshRenderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SkinnedMeshRenderer>.NativeClassPtr);
			SkinnedMeshRenderer.get_qualityDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.get_qualityDelegate>("UnityEngine.SkinnedMeshRenderer::get_quality");
			SkinnedMeshRenderer.set_qualityDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.set_qualityDelegate>("UnityEngine.SkinnedMeshRenderer::set_quality");
			SkinnedMeshRenderer.get_updateWhenOffscreenDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.get_updateWhenOffscreenDelegate>("UnityEngine.SkinnedMeshRenderer::get_updateWhenOffscreen");
			SkinnedMeshRenderer.set_updateWhenOffscreenDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.set_updateWhenOffscreenDelegate>("UnityEngine.SkinnedMeshRenderer::set_updateWhenOffscreen");
			SkinnedMeshRenderer.get_forceMatrixRecalculationPerRenderDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.get_forceMatrixRecalculationPerRenderDelegate>("UnityEngine.SkinnedMeshRenderer::get_forceMatrixRecalculationPerRender");
			SkinnedMeshRenderer.set_forceMatrixRecalculationPerRenderDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.set_forceMatrixRecalculationPerRenderDelegate>("UnityEngine.SkinnedMeshRenderer::set_forceMatrixRecalculationPerRender");
			SkinnedMeshRenderer.get_rootBoneDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.get_rootBoneDelegate>("UnityEngine.SkinnedMeshRenderer::get_rootBone");
			SkinnedMeshRenderer.set_rootBoneDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.set_rootBoneDelegate>("UnityEngine.SkinnedMeshRenderer::set_rootBone");
			SkinnedMeshRenderer.get_bonesDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.get_bonesDelegate>("UnityEngine.SkinnedMeshRenderer::get_bones");
			SkinnedMeshRenderer.set_bonesDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.set_bonesDelegate>("UnityEngine.SkinnedMeshRenderer::set_bones");
			SkinnedMeshRenderer.get_sharedMeshDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.get_sharedMeshDelegate>("UnityEngine.SkinnedMeshRenderer::get_sharedMesh");
			SkinnedMeshRenderer.set_sharedMeshDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.set_sharedMeshDelegate>("UnityEngine.SkinnedMeshRenderer::set_sharedMesh");
			SkinnedMeshRenderer.get_skinnedMotionVectorsDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.get_skinnedMotionVectorsDelegate>("UnityEngine.SkinnedMeshRenderer::get_skinnedMotionVectors");
			SkinnedMeshRenderer.set_skinnedMotionVectorsDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.set_skinnedMotionVectorsDelegate>("UnityEngine.SkinnedMeshRenderer::set_skinnedMotionVectors");
			SkinnedMeshRenderer.GetBlendShapeWeightDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.GetBlendShapeWeightDelegate>("UnityEngine.SkinnedMeshRenderer::GetBlendShapeWeight");
			SkinnedMeshRenderer.SetBlendShapeWeightDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.SetBlendShapeWeightDelegate>("UnityEngine.SkinnedMeshRenderer::SetBlendShapeWeight");
			SkinnedMeshRenderer.BakeMeshDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.BakeMeshDelegate>("UnityEngine.SkinnedMeshRenderer::BakeMesh");
			SkinnedMeshRenderer.GetVertexBufferImplDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.GetVertexBufferImplDelegate>("UnityEngine.SkinnedMeshRenderer::GetVertexBufferImpl");
			SkinnedMeshRenderer.GetPreviousVertexBufferImplDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.GetPreviousVertexBufferImplDelegate>("UnityEngine.SkinnedMeshRenderer::GetPreviousVertexBufferImpl");
			SkinnedMeshRenderer.get_vertexBufferTargetDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.get_vertexBufferTargetDelegate>("UnityEngine.SkinnedMeshRenderer::get_vertexBufferTarget");
			SkinnedMeshRenderer.set_vertexBufferTargetDelegateField = IL2CPP.ResolveICall<SkinnedMeshRenderer.set_vertexBufferTargetDelegate>("UnityEngine.SkinnedMeshRenderer::set_vertexBufferTarget");
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x0003174B File Offset: 0x0002F94B
		public SkinnedMeshRenderer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x00031754 File Offset: 0x0002F954
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x00031766 File Offset: 0x0002F966
		public SkinQuality quality
		{
			get
			{
				return SkinnedMeshRenderer.get_qualityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SkinnedMeshRenderer.set_qualityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x0003177C File Offset: 0x0002F97C
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x0003178E File Offset: 0x0002F98E
		public bool updateWhenOffscreen
		{
			get
			{
				return SkinnedMeshRenderer.get_updateWhenOffscreenDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SkinnedMeshRenderer.set_updateWhenOffscreenDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x000317A4 File Offset: 0x0002F9A4
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x000317B6 File Offset: 0x0002F9B6
		public bool forceMatrixRecalculationPerRender
		{
			get
			{
				return SkinnedMeshRenderer.get_forceMatrixRecalculationPerRenderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SkinnedMeshRenderer.set_forceMatrixRecalculationPerRenderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x000317CC File Offset: 0x0002F9CC
		// (set) Token: 0x06001251 RID: 4689 RVA: 0x00031801 File Offset: 0x0002FA01
		public Transform rootBone
		{
			get
			{
				IntPtr intPtr = SkinnedMeshRenderer.get_rootBoneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				SkinnedMeshRenderer.set_rootBoneDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x0003181C File Offset: 0x0002FA1C
		// (set) Token: 0x06001253 RID: 4691 RVA: 0x00031851 File Offset: 0x0002FA51
		public Il2CppReferenceArray<Transform> bones
		{
			get
			{
				IntPtr intPtr = SkinnedMeshRenderer.get_bonesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Transform>>(intPtr2) : null;
			}
			set
			{
				SkinnedMeshRenderer.set_bonesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x0003186C File Offset: 0x0002FA6C
		// (set) Token: 0x06001255 RID: 4693 RVA: 0x000318A1 File Offset: 0x0002FAA1
		public Mesh sharedMesh
		{
			get
			{
				IntPtr intPtr = SkinnedMeshRenderer.get_sharedMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				SkinnedMeshRenderer.set_sharedMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x000318BC File Offset: 0x0002FABC
		// (set) Token: 0x06001257 RID: 4695 RVA: 0x000318CE File Offset: 0x0002FACE
		public bool skinnedMotionVectors
		{
			get
			{
				return SkinnedMeshRenderer.get_skinnedMotionVectorsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SkinnedMeshRenderer.set_skinnedMotionVectorsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06001258 RID: 4696 RVA: 0x000318E4 File Offset: 0x0002FAE4
		public float GetBlendShapeWeight(int index)
		{
			return SkinnedMeshRenderer.GetBlendShapeWeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x000318FA File Offset: 0x0002FAFA
		public void SetBlendShapeWeight(int index, float value)
		{
			SkinnedMeshRenderer.SetBlendShapeWeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, value);
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x00031914 File Offset: 0x0002FB14
		public void BakeMesh(Mesh mesh)
		{
			this.BakeMesh(mesh, false);
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x00031920 File Offset: 0x0002FB20
		public void BakeMesh(Mesh mesh, bool useScale)
		{
			SkinnedMeshRenderer.BakeMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(mesh), useScale);
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00031940 File Offset: 0x0002FB40
		public GraphicsBuffer GetVertexBuffer()
		{
			bool flag = this == null;
			if (flag)
			{
				throw new NullReferenceException();
			}
			return this.GetVertexBufferImpl();
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x0003196C File Offset: 0x0002FB6C
		public GraphicsBuffer GetPreviousVertexBuffer()
		{
			bool flag = this == null;
			if (flag)
			{
				throw new NullReferenceException();
			}
			return this.GetPreviousVertexBufferImpl();
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00031998 File Offset: 0x0002FB98
		public GraphicsBuffer GetVertexBufferImpl()
		{
			IntPtr intPtr = SkinnedMeshRenderer.GetVertexBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x000319D0 File Offset: 0x0002FBD0
		public GraphicsBuffer GetPreviousVertexBufferImpl()
		{
			IntPtr intPtr = SkinnedMeshRenderer.GetPreviousVertexBufferImplDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicsBuffer>(intPtr2) : null;
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x00031A05 File Offset: 0x0002FC05
		// (set) Token: 0x06001261 RID: 4705 RVA: 0x00031A17 File Offset: 0x0002FC17
		public GraphicsBuffer.Target vertexBufferTarget
		{
			get
			{
				return SkinnedMeshRenderer.get_vertexBufferTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				SkinnedMeshRenderer.set_vertexBufferTargetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x04000A4E RID: 2638
		private static readonly SkinnedMeshRenderer.get_qualityDelegate get_qualityDelegateField;

		// Token: 0x04000A4F RID: 2639
		private static readonly SkinnedMeshRenderer.set_qualityDelegate set_qualityDelegateField;

		// Token: 0x04000A50 RID: 2640
		private static readonly SkinnedMeshRenderer.get_updateWhenOffscreenDelegate get_updateWhenOffscreenDelegateField;

		// Token: 0x04000A51 RID: 2641
		private static readonly SkinnedMeshRenderer.set_updateWhenOffscreenDelegate set_updateWhenOffscreenDelegateField;

		// Token: 0x04000A52 RID: 2642
		private static readonly SkinnedMeshRenderer.get_forceMatrixRecalculationPerRenderDelegate get_forceMatrixRecalculationPerRenderDelegateField;

		// Token: 0x04000A53 RID: 2643
		private static readonly SkinnedMeshRenderer.set_forceMatrixRecalculationPerRenderDelegate set_forceMatrixRecalculationPerRenderDelegateField;

		// Token: 0x04000A54 RID: 2644
		private static readonly SkinnedMeshRenderer.get_rootBoneDelegate get_rootBoneDelegateField;

		// Token: 0x04000A55 RID: 2645
		private static readonly SkinnedMeshRenderer.set_rootBoneDelegate set_rootBoneDelegateField;

		// Token: 0x04000A56 RID: 2646
		private static readonly SkinnedMeshRenderer.get_bonesDelegate get_bonesDelegateField;

		// Token: 0x04000A57 RID: 2647
		private static readonly SkinnedMeshRenderer.set_bonesDelegate set_bonesDelegateField;

		// Token: 0x04000A58 RID: 2648
		private static readonly SkinnedMeshRenderer.get_sharedMeshDelegate get_sharedMeshDelegateField;

		// Token: 0x04000A59 RID: 2649
		private static readonly SkinnedMeshRenderer.set_sharedMeshDelegate set_sharedMeshDelegateField;

		// Token: 0x04000A5A RID: 2650
		private static readonly SkinnedMeshRenderer.get_skinnedMotionVectorsDelegate get_skinnedMotionVectorsDelegateField;

		// Token: 0x04000A5B RID: 2651
		private static readonly SkinnedMeshRenderer.set_skinnedMotionVectorsDelegate set_skinnedMotionVectorsDelegateField;

		// Token: 0x04000A5C RID: 2652
		private static readonly SkinnedMeshRenderer.GetBlendShapeWeightDelegate GetBlendShapeWeightDelegateField;

		// Token: 0x04000A5D RID: 2653
		private static readonly SkinnedMeshRenderer.SetBlendShapeWeightDelegate SetBlendShapeWeightDelegateField;

		// Token: 0x04000A5E RID: 2654
		private static readonly SkinnedMeshRenderer.BakeMeshDelegate BakeMeshDelegateField;

		// Token: 0x04000A5F RID: 2655
		private static readonly SkinnedMeshRenderer.GetVertexBufferImplDelegate GetVertexBufferImplDelegateField;

		// Token: 0x04000A60 RID: 2656
		private static readonly SkinnedMeshRenderer.GetPreviousVertexBufferImplDelegate GetPreviousVertexBufferImplDelegateField;

		// Token: 0x04000A61 RID: 2657
		private static readonly SkinnedMeshRenderer.get_vertexBufferTargetDelegate get_vertexBufferTargetDelegateField;

		// Token: 0x04000A62 RID: 2658
		private static readonly SkinnedMeshRenderer.set_vertexBufferTargetDelegate set_vertexBufferTargetDelegateField;

		// Token: 0x020003D9 RID: 985
		// (Invoke) Token: 0x06001263 RID: 4707
		private delegate SkinQuality get_qualityDelegate(IntPtr @this);

		// Token: 0x020003DA RID: 986
		// (Invoke) Token: 0x06001265 RID: 4709
		private delegate void set_qualityDelegate(IntPtr @this, SkinQuality value);

		// Token: 0x020003DB RID: 987
		// (Invoke) Token: 0x06001267 RID: 4711
		private delegate bool get_updateWhenOffscreenDelegate(IntPtr @this);

		// Token: 0x020003DC RID: 988
		// (Invoke) Token: 0x06001269 RID: 4713
		private delegate void set_updateWhenOffscreenDelegate(IntPtr @this, bool value);

		// Token: 0x020003DD RID: 989
		// (Invoke) Token: 0x0600126B RID: 4715
		private delegate bool get_forceMatrixRecalculationPerRenderDelegate(IntPtr @this);

		// Token: 0x020003DE RID: 990
		// (Invoke) Token: 0x0600126D RID: 4717
		private delegate void set_forceMatrixRecalculationPerRenderDelegate(IntPtr @this, bool value);

		// Token: 0x020003DF RID: 991
		// (Invoke) Token: 0x0600126F RID: 4719
		private delegate IntPtr get_rootBoneDelegate(IntPtr @this);

		// Token: 0x020003E0 RID: 992
		// (Invoke) Token: 0x06001271 RID: 4721
		private delegate void set_rootBoneDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020003E1 RID: 993
		// (Invoke) Token: 0x06001273 RID: 4723
		private delegate IntPtr get_bonesDelegate(IntPtr @this);

		// Token: 0x020003E2 RID: 994
		// (Invoke) Token: 0x06001275 RID: 4725
		private delegate void set_bonesDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020003E3 RID: 995
		// (Invoke) Token: 0x06001277 RID: 4727
		private delegate IntPtr get_sharedMeshDelegate(IntPtr @this);

		// Token: 0x020003E4 RID: 996
		// (Invoke) Token: 0x06001279 RID: 4729
		private delegate void set_sharedMeshDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020003E5 RID: 997
		// (Invoke) Token: 0x0600127B RID: 4731
		private delegate bool get_skinnedMotionVectorsDelegate(IntPtr @this);

		// Token: 0x020003E6 RID: 998
		// (Invoke) Token: 0x0600127D RID: 4733
		private delegate void set_skinnedMotionVectorsDelegate(IntPtr @this, bool value);

		// Token: 0x020003E7 RID: 999
		// (Invoke) Token: 0x0600127F RID: 4735
		private delegate float GetBlendShapeWeightDelegate(IntPtr @this, int index);

		// Token: 0x020003E8 RID: 1000
		// (Invoke) Token: 0x06001281 RID: 4737
		private delegate void SetBlendShapeWeightDelegate(IntPtr @this, int index, float value);

		// Token: 0x020003E9 RID: 1001
		// (Invoke) Token: 0x06001283 RID: 4739
		private delegate void BakeMeshDelegate(IntPtr @this, IntPtr mesh, bool useScale);

		// Token: 0x020003EA RID: 1002
		// (Invoke) Token: 0x06001285 RID: 4741
		private delegate IntPtr GetVertexBufferImplDelegate(IntPtr @this);

		// Token: 0x020003EB RID: 1003
		// (Invoke) Token: 0x06001287 RID: 4743
		private delegate IntPtr GetPreviousVertexBufferImplDelegate(IntPtr @this);

		// Token: 0x020003EC RID: 1004
		// (Invoke) Token: 0x06001289 RID: 4745
		private delegate GraphicsBuffer.Target get_vertexBufferTargetDelegate(IntPtr @this);

		// Token: 0x020003ED RID: 1005
		// (Invoke) Token: 0x0600128B RID: 4747
		private delegate void set_vertexBufferTargetDelegate(IntPtr @this, GraphicsBuffer.Target value);
	}
}
