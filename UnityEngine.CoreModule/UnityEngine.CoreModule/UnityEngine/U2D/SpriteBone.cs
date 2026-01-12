using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.U2D
{
	// Token: 0x02000683 RID: 1667
	[Serializable]
	public sealed class SpriteBone : ValueType
	{
		// Token: 0x060022BF RID: 8895 RVA: 0x0006FE9C File Offset: 0x0006E09C
		// Note: this type is marked as 'beforefieldinit'.
		static SpriteBone()
		{
			Il2CppClassPointerStore<SpriteBone>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.U2D", "SpriteBone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SpriteBone>.NativeClassPtr);
			SpriteBone.NativeFieldInfoPtr_m_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteBone>.NativeClassPtr, "m_Name");
			SpriteBone.NativeFieldInfoPtr_m_Guid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteBone>.NativeClassPtr, "m_Guid");
			SpriteBone.NativeFieldInfoPtr_m_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteBone>.NativeClassPtr, "m_Position");
			SpriteBone.NativeFieldInfoPtr_m_Rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteBone>.NativeClassPtr, "m_Rotation");
			SpriteBone.NativeFieldInfoPtr_m_Length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteBone>.NativeClassPtr, "m_Length");
			SpriteBone.NativeFieldInfoPtr_m_ParentId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteBone>.NativeClassPtr, "m_ParentId");
			SpriteBone.NativeFieldInfoPtr_m_Color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SpriteBone>.NativeClassPtr, "m_Color");
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x00004B12 File Offset: 0x00002D12
		public SpriteBone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x0006FF58 File Offset: 0x0006E158
		public SpriteBone()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SpriteBone>.NativeClassPtr))
		{
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060022C2 RID: 8898 RVA: 0x0006FF6C File Offset: 0x0006E16C
		// (set) Token: 0x060022C3 RID: 8899 RVA: 0x0006FF95 File Offset: 0x0006E195
		public unsafe string m_Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060022C4 RID: 8900 RVA: 0x0006FFBC File Offset: 0x0006E1BC
		// (set) Token: 0x060022C5 RID: 8901 RVA: 0x0006FFE5 File Offset: 0x0006E1E5
		public unsafe string m_Guid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Guid);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Guid), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060022C6 RID: 8902 RVA: 0x0007000C File Offset: 0x0006E20C
		// (set) Token: 0x060022C7 RID: 8903 RVA: 0x00070034 File Offset: 0x0006E234
		public unsafe Vector3 m_Position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Position)) = value;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060022C8 RID: 8904 RVA: 0x00070058 File Offset: 0x0006E258
		// (set) Token: 0x060022C9 RID: 8905 RVA: 0x00070080 File Offset: 0x0006E280
		public unsafe Quaternion m_Rotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Rotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Rotation)) = value;
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060022CA RID: 8906 RVA: 0x000700A4 File Offset: 0x0006E2A4
		// (set) Token: 0x060022CB RID: 8907 RVA: 0x000700CC File Offset: 0x0006E2CC
		public unsafe float m_Length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Length)) = value;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060022CC RID: 8908 RVA: 0x000700F0 File Offset: 0x0006E2F0
		// (set) Token: 0x060022CD RID: 8909 RVA: 0x00070118 File Offset: 0x0006E318
		public unsafe int m_ParentId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_ParentId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_ParentId)) = value;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060022CE RID: 8910 RVA: 0x0007013C File Offset: 0x0006E33C
		// (set) Token: 0x060022CF RID: 8911 RVA: 0x00070164 File Offset: 0x0006E364
		public unsafe Color32 m_Color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SpriteBone.NativeFieldInfoPtr_m_Color)) = value;
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060022D0 RID: 8912 RVA: 0x00070188 File Offset: 0x0006E388
		// (set) Token: 0x060022D1 RID: 8913 RVA: 0x000701A0 File Offset: 0x0006E3A0
		public string name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060022D2 RID: 8914 RVA: 0x000701AC File Offset: 0x0006E3AC
		// (set) Token: 0x060022D3 RID: 8915 RVA: 0x000701C4 File Offset: 0x0006E3C4
		public string guid
		{
			get
			{
				return this.m_Guid;
			}
			set
			{
				this.m_Guid = value;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060022D4 RID: 8916 RVA: 0x000701D0 File Offset: 0x0006E3D0
		// (set) Token: 0x060022D5 RID: 8917 RVA: 0x000701E8 File Offset: 0x0006E3E8
		public Vector3 position
		{
			get
			{
				return this.m_Position;
			}
			set
			{
				this.m_Position = value;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060022D6 RID: 8918 RVA: 0x000701F4 File Offset: 0x0006E3F4
		// (set) Token: 0x060022D7 RID: 8919 RVA: 0x0007020C File Offset: 0x0006E40C
		public Quaternion rotation
		{
			get
			{
				return this.m_Rotation;
			}
			set
			{
				this.m_Rotation = value;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060022D8 RID: 8920 RVA: 0x00070218 File Offset: 0x0006E418
		// (set) Token: 0x060022D9 RID: 8921 RVA: 0x00070230 File Offset: 0x0006E430
		public float length
		{
			get
			{
				return this.m_Length;
			}
			set
			{
				this.m_Length = value;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060022DA RID: 8922 RVA: 0x0007023C File Offset: 0x0006E43C
		// (set) Token: 0x060022DB RID: 8923 RVA: 0x00070254 File Offset: 0x0006E454
		public int parentId
		{
			get
			{
				return this.m_ParentId;
			}
			set
			{
				this.m_ParentId = value;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060022DC RID: 8924 RVA: 0x00070260 File Offset: 0x0006E460
		// (set) Token: 0x060022DD RID: 8925 RVA: 0x00070278 File Offset: 0x0006E478
		public Color32 color
		{
			get
			{
				return this.m_Color;
			}
			set
			{
				this.m_Color = value;
			}
		}

		// Token: 0x04001598 RID: 5528
		private static readonly IntPtr NativeFieldInfoPtr_m_Name;

		// Token: 0x04001599 RID: 5529
		private static readonly IntPtr NativeFieldInfoPtr_m_Guid;

		// Token: 0x0400159A RID: 5530
		private static readonly IntPtr NativeFieldInfoPtr_m_Position;

		// Token: 0x0400159B RID: 5531
		private static readonly IntPtr NativeFieldInfoPtr_m_Rotation;

		// Token: 0x0400159C RID: 5532
		private static readonly IntPtr NativeFieldInfoPtr_m_Length;

		// Token: 0x0400159D RID: 5533
		private static readonly IntPtr NativeFieldInfoPtr_m_ParentId;

		// Token: 0x0400159E RID: 5534
		private static readonly IntPtr NativeFieldInfoPtr_m_Color;
	}
}
