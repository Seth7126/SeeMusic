using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000B46 RID: 2886
	public sealed class BillboardAsset : Object
	{
		// Token: 0x060038F8 RID: 14584 RVA: 0x000B17D3 File Offset: 0x000AF9D3
		public static void Internal_Create(BillboardAsset obj)
		{
			BillboardAsset.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(obj));
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060038FA RID: 14586 RVA: 0x000B196C File Offset: 0x000AFB6C
		// (set) Token: 0x060038FB RID: 14587 RVA: 0x000B197E File Offset: 0x000AFB7E
		public float width
		{
			get
			{
				return BillboardAsset.get_widthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BillboardAsset.set_widthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060038FC RID: 14588 RVA: 0x000B1994 File Offset: 0x000AFB94
		// (set) Token: 0x060038FD RID: 14589 RVA: 0x000B19A6 File Offset: 0x000AFBA6
		public float height
		{
			get
			{
				return BillboardAsset.get_heightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BillboardAsset.set_heightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060038FE RID: 14590 RVA: 0x000B19BC File Offset: 0x000AFBBC
		// (set) Token: 0x060038FF RID: 14591 RVA: 0x000B19CE File Offset: 0x000AFBCE
		public float bottom
		{
			get
			{
				return BillboardAsset.get_bottomDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				BillboardAsset.set_bottomDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06003900 RID: 14592 RVA: 0x000B19E4 File Offset: 0x000AFBE4
		public int imageCount
		{
			get
			{
				return BillboardAsset.get_imageCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06003901 RID: 14593 RVA: 0x000B19F6 File Offset: 0x000AFBF6
		public int vertexCount
		{
			get
			{
				return BillboardAsset.get_vertexCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06003902 RID: 14594 RVA: 0x000B1A08 File Offset: 0x000AFC08
		public int indexCount
		{
			get
			{
				return BillboardAsset.get_indexCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06003903 RID: 14595 RVA: 0x000B1A1C File Offset: 0x000AFC1C
		// (set) Token: 0x06003904 RID: 14596 RVA: 0x000B1A51 File Offset: 0x000AFC51
		public Material material
		{
			get
			{
				IntPtr intPtr = BillboardAsset.get_materialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				BillboardAsset.set_materialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06003905 RID: 14597 RVA: 0x000B1A6C File Offset: 0x000AFC6C
		public void GetImageTexCoords(List<Vector4> imageTexCoords)
		{
			bool flag = imageTexCoords == null;
			if (flag)
			{
				throw new ArgumentNullException("imageTexCoords");
			}
			this.GetImageTexCoordsInternal(imageTexCoords);
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x000B1A98 File Offset: 0x000AFC98
		public Il2CppStructArray<Vector4> GetImageTexCoords()
		{
			IntPtr intPtr = BillboardAsset.GetImageTexCoordsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
		}

		// Token: 0x06003907 RID: 14599 RVA: 0x000B1ACD File Offset: 0x000AFCCD
		public void GetImageTexCoordsInternal(Object list)
		{
			BillboardAsset.GetImageTexCoordsInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(list));
		}

		// Token: 0x06003908 RID: 14600 RVA: 0x000B1AE8 File Offset: 0x000AFCE8
		public void SetImageTexCoords(List<Vector4> imageTexCoords)
		{
			bool flag = imageTexCoords == null;
			if (flag)
			{
				throw new ArgumentNullException("imageTexCoords");
			}
			this.SetImageTexCoordsInternalList(imageTexCoords);
		}

		// Token: 0x06003909 RID: 14601 RVA: 0x000B1B11 File Offset: 0x000AFD11
		public void SetImageTexCoords(Il2CppStructArray<Vector4> imageTexCoords)
		{
			BillboardAsset.SetImageTexCoordsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(imageTexCoords));
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x000B1B2C File Offset: 0x000AFD2C
		public void SetImageTexCoordsInternalList(Object list)
		{
			BillboardAsset.SetImageTexCoordsInternalListDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(list));
		}

		// Token: 0x0600390B RID: 14603 RVA: 0x000B1B48 File Offset: 0x000AFD48
		public void GetVertices(List<Vector2> vertices)
		{
			bool flag = vertices == null;
			if (flag)
			{
				throw new ArgumentNullException("vertices");
			}
			this.GetVerticesInternal(vertices);
		}

		// Token: 0x0600390C RID: 14604 RVA: 0x000B1B74 File Offset: 0x000AFD74
		public Il2CppStructArray<Vector2> GetVertices()
		{
			IntPtr intPtr = BillboardAsset.GetVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
		}

		// Token: 0x0600390D RID: 14605 RVA: 0x000B1BA9 File Offset: 0x000AFDA9
		public void GetVerticesInternal(Object list)
		{
			BillboardAsset.GetVerticesInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(list));
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x000B1BC4 File Offset: 0x000AFDC4
		public void SetVertices(List<Vector2> vertices)
		{
			bool flag = vertices == null;
			if (flag)
			{
				throw new ArgumentNullException("vertices");
			}
			this.SetVerticesInternalList(vertices);
		}

		// Token: 0x0600390F RID: 14607 RVA: 0x000B1BED File Offset: 0x000AFDED
		public void SetVertices(Il2CppStructArray<Vector2> vertices)
		{
			BillboardAsset.SetVerticesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(vertices));
		}

		// Token: 0x06003910 RID: 14608 RVA: 0x000B1C08 File Offset: 0x000AFE08
		public void SetVerticesInternalList(Object list)
		{
			BillboardAsset.SetVerticesInternalListDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(list));
		}

		// Token: 0x06003911 RID: 14609 RVA: 0x000B1C24 File Offset: 0x000AFE24
		public void GetIndices(List<ushort> indices)
		{
			bool flag = indices == null;
			if (flag)
			{
				throw new ArgumentNullException("indices");
			}
			this.GetIndicesInternal(indices);
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x000B1C50 File Offset: 0x000AFE50
		public Il2CppStructArray<ushort> GetIndices()
		{
			IntPtr intPtr = BillboardAsset.GetIndicesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ushort>>(intPtr2) : null;
		}

		// Token: 0x06003913 RID: 14611 RVA: 0x000B1C85 File Offset: 0x000AFE85
		public void GetIndicesInternal(Object list)
		{
			BillboardAsset.GetIndicesInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(list));
		}

		// Token: 0x06003914 RID: 14612 RVA: 0x000B1CA0 File Offset: 0x000AFEA0
		public void SetIndices(List<ushort> indices)
		{
			bool flag = indices == null;
			if (flag)
			{
				throw new ArgumentNullException("indices");
			}
			this.SetIndicesInternalList(indices);
		}

		// Token: 0x06003915 RID: 14613 RVA: 0x000B1CC9 File Offset: 0x000AFEC9
		public void SetIndices(Il2CppStructArray<ushort> indices)
		{
			BillboardAsset.SetIndicesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(indices));
		}

		// Token: 0x06003916 RID: 14614 RVA: 0x000B1CE4 File Offset: 0x000AFEE4
		public void SetIndicesInternalList(Object list)
		{
			BillboardAsset.SetIndicesInternalListDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(list));
		}

		// Token: 0x06003917 RID: 14615 RVA: 0x000B1CFF File Offset: 0x000AFEFF
		public void MakeMaterialProperties(MaterialPropertyBlock properties, Camera camera)
		{
			BillboardAsset.MakeMaterialPropertiesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(properties), IL2CPP.Il2CppObjectBaseToPtr(camera));
		}

		// Token: 0x04002502 RID: 9474
		private static readonly BillboardAsset.Internal_CreateDelegate Internal_CreateDelegateField = IL2CPP.ResolveICall<BillboardAsset.Internal_CreateDelegate>("UnityEngine.BillboardAsset::Internal_Create");

		// Token: 0x04002503 RID: 9475
		private static readonly BillboardAsset.get_widthDelegate get_widthDelegateField = IL2CPP.ResolveICall<BillboardAsset.get_widthDelegate>("UnityEngine.BillboardAsset::get_width");

		// Token: 0x04002504 RID: 9476
		private static readonly BillboardAsset.set_widthDelegate set_widthDelegateField = IL2CPP.ResolveICall<BillboardAsset.set_widthDelegate>("UnityEngine.BillboardAsset::set_width");

		// Token: 0x04002505 RID: 9477
		private static readonly BillboardAsset.get_heightDelegate get_heightDelegateField = IL2CPP.ResolveICall<BillboardAsset.get_heightDelegate>("UnityEngine.BillboardAsset::get_height");

		// Token: 0x04002506 RID: 9478
		private static readonly BillboardAsset.set_heightDelegate set_heightDelegateField = IL2CPP.ResolveICall<BillboardAsset.set_heightDelegate>("UnityEngine.BillboardAsset::set_height");

		// Token: 0x04002507 RID: 9479
		private static readonly BillboardAsset.get_bottomDelegate get_bottomDelegateField = IL2CPP.ResolveICall<BillboardAsset.get_bottomDelegate>("UnityEngine.BillboardAsset::get_bottom");

		// Token: 0x04002508 RID: 9480
		private static readonly BillboardAsset.set_bottomDelegate set_bottomDelegateField = IL2CPP.ResolveICall<BillboardAsset.set_bottomDelegate>("UnityEngine.BillboardAsset::set_bottom");

		// Token: 0x04002509 RID: 9481
		private static readonly BillboardAsset.get_imageCountDelegate get_imageCountDelegateField = IL2CPP.ResolveICall<BillboardAsset.get_imageCountDelegate>("UnityEngine.BillboardAsset::get_imageCount");

		// Token: 0x0400250A RID: 9482
		private static readonly BillboardAsset.get_vertexCountDelegate get_vertexCountDelegateField = IL2CPP.ResolveICall<BillboardAsset.get_vertexCountDelegate>("UnityEngine.BillboardAsset::get_vertexCount");

		// Token: 0x0400250B RID: 9483
		private static readonly BillboardAsset.get_indexCountDelegate get_indexCountDelegateField = IL2CPP.ResolveICall<BillboardAsset.get_indexCountDelegate>("UnityEngine.BillboardAsset::get_indexCount");

		// Token: 0x0400250C RID: 9484
		private static readonly BillboardAsset.get_materialDelegate get_materialDelegateField = IL2CPP.ResolveICall<BillboardAsset.get_materialDelegate>("UnityEngine.BillboardAsset::get_material");

		// Token: 0x0400250D RID: 9485
		private static readonly BillboardAsset.set_materialDelegate set_materialDelegateField = IL2CPP.ResolveICall<BillboardAsset.set_materialDelegate>("UnityEngine.BillboardAsset::set_material");

		// Token: 0x0400250E RID: 9486
		private static readonly BillboardAsset.GetImageTexCoordsDelegate GetImageTexCoordsDelegateField = IL2CPP.ResolveICall<BillboardAsset.GetImageTexCoordsDelegate>("UnityEngine.BillboardAsset::GetImageTexCoords");

		// Token: 0x0400250F RID: 9487
		private static readonly BillboardAsset.GetImageTexCoordsInternalDelegate GetImageTexCoordsInternalDelegateField = IL2CPP.ResolveICall<BillboardAsset.GetImageTexCoordsInternalDelegate>("UnityEngine.BillboardAsset::GetImageTexCoordsInternal");

		// Token: 0x04002510 RID: 9488
		private static readonly BillboardAsset.SetImageTexCoordsDelegate SetImageTexCoordsDelegateField = IL2CPP.ResolveICall<BillboardAsset.SetImageTexCoordsDelegate>("UnityEngine.BillboardAsset::SetImageTexCoords");

		// Token: 0x04002511 RID: 9489
		private static readonly BillboardAsset.SetImageTexCoordsInternalListDelegate SetImageTexCoordsInternalListDelegateField = IL2CPP.ResolveICall<BillboardAsset.SetImageTexCoordsInternalListDelegate>("UnityEngine.BillboardAsset::SetImageTexCoordsInternalList");

		// Token: 0x04002512 RID: 9490
		private static readonly BillboardAsset.GetVerticesDelegate GetVerticesDelegateField = IL2CPP.ResolveICall<BillboardAsset.GetVerticesDelegate>("UnityEngine.BillboardAsset::GetVertices");

		// Token: 0x04002513 RID: 9491
		private static readonly BillboardAsset.GetVerticesInternalDelegate GetVerticesInternalDelegateField = IL2CPP.ResolveICall<BillboardAsset.GetVerticesInternalDelegate>("UnityEngine.BillboardAsset::GetVerticesInternal");

		// Token: 0x04002514 RID: 9492
		private static readonly BillboardAsset.SetVerticesDelegate SetVerticesDelegateField = IL2CPP.ResolveICall<BillboardAsset.SetVerticesDelegate>("UnityEngine.BillboardAsset::SetVertices");

		// Token: 0x04002515 RID: 9493
		private static readonly BillboardAsset.SetVerticesInternalListDelegate SetVerticesInternalListDelegateField = IL2CPP.ResolveICall<BillboardAsset.SetVerticesInternalListDelegate>("UnityEngine.BillboardAsset::SetVerticesInternalList");

		// Token: 0x04002516 RID: 9494
		private static readonly BillboardAsset.GetIndicesDelegate GetIndicesDelegateField = IL2CPP.ResolveICall<BillboardAsset.GetIndicesDelegate>("UnityEngine.BillboardAsset::GetIndices");

		// Token: 0x04002517 RID: 9495
		private static readonly BillboardAsset.GetIndicesInternalDelegate GetIndicesInternalDelegateField = IL2CPP.ResolveICall<BillboardAsset.GetIndicesInternalDelegate>("UnityEngine.BillboardAsset::GetIndicesInternal");

		// Token: 0x04002518 RID: 9496
		private static readonly BillboardAsset.SetIndicesDelegate SetIndicesDelegateField = IL2CPP.ResolveICall<BillboardAsset.SetIndicesDelegate>("UnityEngine.BillboardAsset::SetIndices");

		// Token: 0x04002519 RID: 9497
		private static readonly BillboardAsset.SetIndicesInternalListDelegate SetIndicesInternalListDelegateField = IL2CPP.ResolveICall<BillboardAsset.SetIndicesInternalListDelegate>("UnityEngine.BillboardAsset::SetIndicesInternalList");

		// Token: 0x0400251A RID: 9498
		private static readonly BillboardAsset.MakeMaterialPropertiesDelegate MakeMaterialPropertiesDelegateField = IL2CPP.ResolveICall<BillboardAsset.MakeMaterialPropertiesDelegate>("UnityEngine.BillboardAsset::MakeMaterialProperties");

		// Token: 0x02000B47 RID: 2887
		// (Invoke) Token: 0x06003919 RID: 14617
		private delegate void Internal_CreateDelegate(IntPtr obj);

		// Token: 0x02000B48 RID: 2888
		// (Invoke) Token: 0x0600391B RID: 14619
		private delegate float get_widthDelegate(IntPtr @this);

		// Token: 0x02000B49 RID: 2889
		// (Invoke) Token: 0x0600391D RID: 14621
		private delegate void set_widthDelegate(IntPtr @this, float value);

		// Token: 0x02000B4A RID: 2890
		// (Invoke) Token: 0x0600391F RID: 14623
		private delegate float get_heightDelegate(IntPtr @this);

		// Token: 0x02000B4B RID: 2891
		// (Invoke) Token: 0x06003921 RID: 14625
		private delegate void set_heightDelegate(IntPtr @this, float value);

		// Token: 0x02000B4C RID: 2892
		// (Invoke) Token: 0x06003923 RID: 14627
		private delegate float get_bottomDelegate(IntPtr @this);

		// Token: 0x02000B4D RID: 2893
		// (Invoke) Token: 0x06003925 RID: 14629
		private delegate void set_bottomDelegate(IntPtr @this, float value);

		// Token: 0x02000B4E RID: 2894
		// (Invoke) Token: 0x06003927 RID: 14631
		private delegate int get_imageCountDelegate(IntPtr @this);

		// Token: 0x02000B4F RID: 2895
		// (Invoke) Token: 0x06003929 RID: 14633
		private delegate int get_vertexCountDelegate(IntPtr @this);

		// Token: 0x02000B50 RID: 2896
		// (Invoke) Token: 0x0600392B RID: 14635
		private delegate int get_indexCountDelegate(IntPtr @this);

		// Token: 0x02000B51 RID: 2897
		// (Invoke) Token: 0x0600392D RID: 14637
		private delegate IntPtr get_materialDelegate(IntPtr @this);

		// Token: 0x02000B52 RID: 2898
		// (Invoke) Token: 0x0600392F RID: 14639
		private delegate void set_materialDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000B53 RID: 2899
		// (Invoke) Token: 0x06003931 RID: 14641
		private delegate IntPtr GetImageTexCoordsDelegate(IntPtr @this);

		// Token: 0x02000B54 RID: 2900
		// (Invoke) Token: 0x06003933 RID: 14643
		private delegate void GetImageTexCoordsInternalDelegate(IntPtr @this, IntPtr list);

		// Token: 0x02000B55 RID: 2901
		// (Invoke) Token: 0x06003935 RID: 14645
		private delegate void SetImageTexCoordsDelegate(IntPtr @this, IntPtr imageTexCoords);

		// Token: 0x02000B56 RID: 2902
		// (Invoke) Token: 0x06003937 RID: 14647
		private delegate void SetImageTexCoordsInternalListDelegate(IntPtr @this, IntPtr list);

		// Token: 0x02000B57 RID: 2903
		// (Invoke) Token: 0x06003939 RID: 14649
		private delegate IntPtr GetVerticesDelegate(IntPtr @this);

		// Token: 0x02000B58 RID: 2904
		// (Invoke) Token: 0x0600393B RID: 14651
		private delegate void GetVerticesInternalDelegate(IntPtr @this, IntPtr list);

		// Token: 0x02000B59 RID: 2905
		// (Invoke) Token: 0x0600393D RID: 14653
		private delegate void SetVerticesDelegate(IntPtr @this, IntPtr vertices);

		// Token: 0x02000B5A RID: 2906
		// (Invoke) Token: 0x0600393F RID: 14655
		private delegate void SetVerticesInternalListDelegate(IntPtr @this, IntPtr list);

		// Token: 0x02000B5B RID: 2907
		// (Invoke) Token: 0x06003941 RID: 14657
		private delegate IntPtr GetIndicesDelegate(IntPtr @this);

		// Token: 0x02000B5C RID: 2908
		// (Invoke) Token: 0x06003943 RID: 14659
		private delegate void GetIndicesInternalDelegate(IntPtr @this, IntPtr list);

		// Token: 0x02000B5D RID: 2909
		// (Invoke) Token: 0x06003945 RID: 14661
		private delegate void SetIndicesDelegate(IntPtr @this, IntPtr indices);

		// Token: 0x02000B5E RID: 2910
		// (Invoke) Token: 0x06003947 RID: 14663
		private delegate void SetIndicesInternalListDelegate(IntPtr @this, IntPtr list);

		// Token: 0x02000B5F RID: 2911
		// (Invoke) Token: 0x06003949 RID: 14665
		private delegate void MakeMaterialPropertiesDelegate(IntPtr @this, IntPtr properties, IntPtr camera);
	}
}
